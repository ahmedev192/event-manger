/* Stall room design editor
 * - Fabric.js based drag-only placement (no resize/rotate)
 * - Snap-to-grid (configurable in inches)
 * - Undo/Redo using serialized layout snapshots
 * - Lightweight isometric 3D preview (2D canvas) based on the same inches model
 */

(function () {
    const design = window.stallRoomDesign || {};

    // Toggle verbose logging for debugging.
    // Usage: append `?debug=1` to the page URL.
    const DEBUG = (new URLSearchParams(window.location.search)).get('debug') === '1';
    function dlog() {
        if (!DEBUG) return;
        console.log.apply(console, ['[roomdesign-editor]'].concat(Array.from(arguments)));
    }
    function dwarn() {
        if (!DEBUG) return;
        console.warn.apply(console, ['[roomdesign-editor]'].concat(Array.from(arguments)));
    }
    function derr() {
        if (!DEBUG) return;
        console.error.apply(console, ['[roomdesign-editor]'].concat(Array.from(arguments)));
    }

    const canvasEl = document.getElementById("roomCanvas");
    const previewEl = document.getElementById("preview3d");
    const previewWebglEl = document.getElementById("preview3dWebgl");
    const preview3dWebglToggle = document.getElementById("preview3dWebglToggle");
    const gridInput = document.getElementById("gridInchesInput");
    const selectedItemLabel = document.getElementById("selectedItemLabel");

    if (!canvasEl || !previewEl) {
        // Page might be partially loaded.
        dlog('Missing required DOM nodes:', {
            hasCanvas: !!canvasEl,
            hasPreview: !!previewEl,
            url: location && location.href
        });
        return;
    }

    let fabricCanvas = null;
    let previewCtx = previewEl.getContext("2d");

    dlog('Booting with window.stallRoomDesign:', design);

    /** Target pixel budget for the editor (room + staging strip must fit in width). */
    const baseCanvasWidthPx = 800;
    const baseCanvasHeightPx = 460;
    /** Logical inches reserved beside the stall for overflow placement (scaled with the room). */
    const stagingStripInches = 32;
    const stagingStripInchesY = 32;

    let roomWidthInches = Number(design.roomWidthInches || 0);
    let roomDepthInches = Number(design.roomDepthInches || 0);

    let scaleInchesToPx = 1; // computed from room size
    let roomWidthPx = 0;
    let roomDepthPx = 0;
    /** Extra canvas size (px) beyond the stall for overflow placement (right + below). */
    let workspacePadPx = 0;
    let workspacePadYPx = 0;
    let canvasWorkspaceWidthPx = 0;
    let canvasWorkspaceHeightPx = 0;

    let roomGridInches = Number(design.gridInches || (gridInput ? gridInput.value : 1));
    let gridPx = 1;

    dlog('Initial design values (raw):', {
        bookingId: design.bookingId,
        roomWidthInches: design.roomWidthInches,
        roomDepthInches: design.roomDepthInches,
        gridInches: design.gridInches,
        savedLayoutJsonType: typeof design.savedLayoutJson,
        savedLayoutJsonPreview: typeof design.savedLayoutJson === 'string'
            ? (design.savedLayoutJson.length + ' chars: ' + design.savedLayoutJson.slice(0, 120))
            : design.savedLayoutJson
    });

    let isRestoring = false;
    let suppressHistory = false;
    let historyUndoStack = [];
    let historyRedoStack = [];

    // Used to avoid pushing dozens of snapshots while dragging.
    let moveDirty = false;

    // Visual-only dragover preview (ghost). Not part of layout/history.
    let ghostRect = null;

    // WebGL (Three.js) preview state.
    let webglLastLayoutObj = null;
    let webgl = {
        renderer: null,
        scene: null,
        camera: null,
        floor: null
    };
    const WEBGL_UNIT_SCALE = 10; // purely for camera/framing; keeps geometry proportions from inches
    const DEFAULT_ITEM_HEIGHT_INCHES = 12; // masters store only W/D; height is visual-only.

    function isWebglModeEnabled() {
        return !!(preview3dWebglToggle && preview3dWebglToggle.checked);
    }

    function syncPreviewVisibility() {
        if (!previewWebglEl) return;
        const enable = isWebglModeEnabled();
        previewWebglEl.style.display = enable ? "block" : "none";
        previewEl.style.display = enable ? "none" : "block";
    }

    function ensureWebglInitialized() {
        if (!previewWebglEl) return false;
        if (!window.THREE) return false; // CDN might be blocked/offline.
        if (webgl.renderer && webgl.scene && webgl.camera) return true;

        const width = Math.max(320, previewWebglEl.clientWidth || 900);
        const height = Math.max(180, previewWebglEl.clientHeight || 350);

        webgl.renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
        webgl.renderer.setSize(width, height, false);
        webgl.renderer.setPixelRatio(window.devicePixelRatio || 1);
        previewWebglEl.innerHTML = "";
        previewWebglEl.appendChild(webgl.renderer.domElement);

        webgl.scene = new THREE.Scene();
        webgl.scene.background = null;

        const roomW = Math.max(1, roomWidthInches) * WEBGL_UNIT_SCALE;
        const roomD = Math.max(1, roomDepthInches) * WEBGL_UNIT_SCALE;
        const centerX = roomW / 2;
        const centerZ = roomD / 2;

        const camDist = (roomW + roomD) * 0.75 + 40;
        webgl.camera = new THREE.PerspectiveCamera(45, width / height, 0.1, camDist * 3);
        // Isometric-ish angle.
        webgl.camera.position.set(centerX * 1.35, camDist * 0.55, centerZ * 1.35);
        webgl.camera.lookAt(centerX, 0, centerZ);

        const ambient = new THREE.AmbientLight(0xffffff, 0.75);
        webgl.scene.add(ambient);

        const dir = new THREE.DirectionalLight(0xffffff, 0.85);
        dir.position.set(centerX, camDist, centerZ);
        webgl.scene.add(dir);

        // Floor.
        const floorGeom = new THREE.PlaneGeometry(roomW, roomD);
        const floorMat = new THREE.MeshStandardMaterial({
            color: 0xE7EEF8,
            roughness: 0.85,
            metalness: 0.0,
            side: THREE.DoubleSide,
            transparent: true,
            opacity: 0.95
        });
        webgl.floor = new THREE.Mesh(floorGeom, floorMat);
        webgl.floor.rotation.x = -Math.PI / 2;
        webgl.floor.position.y = 0;
        webgl.scene.add(webgl.floor);

        window.addEventListener("resize", () => {
            if (!webgl.renderer || !previewWebglEl) return;
            const w = Math.max(320, previewWebglEl.clientWidth || 900);
            const h = Math.max(180, previewWebglEl.clientHeight || 350);
            webgl.renderer.setSize(w, h, false);
            webgl.camera.aspect = w / h;
            webgl.camera.updateProjectionMatrix();
            webgl.renderer.render(webgl.scene, webgl.camera);
        });

        return true;
    }

    function clearWebglBoxes() {
        if (!webgl.scene) return;
        // Remove everything except lights and the floor mesh.
        const keep = new Set([webgl.floor]);
        webgl.scene.children.slice().forEach(obj => {
            if (!obj) return;
            if (keep.has(obj)) return;
            // lights should have isLight flag.
            if (obj.isLight) return;
            webgl.scene.remove(obj);
        });
    }

    function renderWebglFromLayout(layoutObj) {
        if (!previewWebglEl) return;
        if (!isWebglModeEnabled()) return;
        if (!ensureWebglInitialized()) return;

        const rw = Math.max(320, previewWebglEl.clientWidth || 1200);
        const rh = Math.max(180, previewWebglEl.clientHeight || 420);
        webgl.renderer.setSize(rw, rh, false);
        webgl.renderer.setPixelRatio(window.devicePixelRatio || 1);
        webgl.camera.aspect = rw / rh;
        webgl.camera.updateProjectionMatrix();

        const layoutItems = (layoutObj && Array.isArray(layoutObj.items)) ? layoutObj.items : [];
        const wRoom = Math.max(1, Number(layoutObj && layoutObj.room ? layoutObj.room.widthInches : roomWidthInches) || roomWidthInches);
        const dRoom = Math.max(1, Number(layoutObj && layoutObj.room ? layoutObj.room.depthInches : roomDepthInches) || roomDepthInches);

        let floorWInches = wRoom;
        let floorDInches = dRoom;
        layoutItems.forEach(item => {
            const xi = Number(item.xInches || 0);
            const yi = Number(item.yInches || 0);
            const wi = Number(item.widthInches || 0);
            const di = Number(item.depthInches || 0);
            if (wi <= 0 || di <= 0) return;
            floorWInches = Math.max(floorWInches, xi + wi);
            floorDInches = Math.max(floorDInches, yi + di);
        });

        const roomW = floorWInches * WEBGL_UNIT_SCALE;
        const roomD = floorDInches * WEBGL_UNIT_SCALE;
        if (webgl.floor) {
            // Recreate floor to match current room grid size/room dimensions.
            webgl.floor.geometry.dispose && webgl.floor.geometry.dispose();
            const floorGeom = new THREE.PlaneGeometry(roomW, roomD);
            webgl.floor.geometry = floorGeom;
        }

        // Update camera framing based on room size.
        const centerX = roomW / 2;
        const centerZ = roomD / 2;
        const camDist = (roomW + roomD) * 0.75 + 40;
        webgl.camera.position.set(centerX * 1.35, camDist * 0.55, centerZ * 1.35);
        webgl.camera.lookAt(centerX, 0, centerZ);
        webgl.camera.near = 0.1;
        webgl.camera.far = camDist * 3;
        webgl.camera.updateProjectionMatrix();

        clearWebglBoxes();

        const boxHeightWorld = DEFAULT_ITEM_HEIGHT_INCHES * WEBGL_UNIT_SCALE * 0.12; // visual-only scale
        const sortedItems = layoutItems.slice().sort((a, b) => {
            const ax = Number(a.xInches || 0) + Number(a.yInches || 0);
            const bx = Number(b.xInches || 0) + Number(b.yInches || 0);
            return ax - bx;
        });

        sortedItems.forEach((item, idx) => {
            const xIn = Number(item.xInches || 0);
            const yIn = Number(item.yInches || 0);
            const iw = Number(item.widthInches || 0);
            const id = Number(item.depthInches || 0);
            if (iw <= 0 || id <= 0) return;

            const isOversize = (iw > wRoom) || (id > dRoom);
            const wWorld = iw * WEBGL_UNIT_SCALE;
            const dWorld = id * WEBGL_UNIT_SCALE;

            const geom = new THREE.BoxGeometry(wWorld, boxHeightWorld, dWorld);
            const mat = new THREE.MeshStandardMaterial({
                color: isOversize ? 0xFF9800 : 0x087AEB,
                transparent: true,
                opacity: 0.55,
                depthWrite: false,
                roughness: 0.55,
                metalness: 0.05
            });

            const mesh = new THREE.Mesh(geom, mat);
            mesh.renderOrder = idx;
            // Align with 2D: x/y inches are the top-left corner in the 2D canvas model.
            const cx = xIn * WEBGL_UNIT_SCALE + wWorld / 2;
            const cz = yIn * WEBGL_UNIT_SCALE + dWorld / 2;
            mesh.position.set(cx, boxHeightWorld / 2, cz);
            webgl.scene.add(mesh);
        });

        webgl.renderer.render(webgl.scene, webgl.camera);
    }

    function renderPreviews(layoutObj) {
        webglLastLayoutObj = layoutObj;
        syncPreviewVisibility();
        renderPreviewFromLayout(layoutObj);
        if (isWebglModeEnabled()) {
            renderWebglFromLayout(layoutObj);
        }
    }

    // Keep preview panels in sync with the toggle.
    if (preview3dWebglToggle) {
        preview3dWebglToggle.addEventListener("change", () => {
            syncPreviewVisibility();
            const layout = webglLastLayoutObj || serializeLayout();
            if (isWebglModeEnabled()) renderWebglFromLayout(layout);
            else renderPreviewFromLayout(layout);
        });
    }

    function getGridInches() {
        const v = Number(gridInput && gridInput.value ? gridInput.value : roomGridInches);
        const now = Date.now();
        if (!getGridInches._lastLogTs || now - getGridInches._lastLogTs > 5000) {
            getGridInches._lastLogTs = now;
            dlog('getGridInches ->', v, {
                gridInputValue: gridInput && gridInput.value,
                roomGridInches,
            });
        }

        // UX: If grid is bigger than the room, snap will collapse everything to (0,0).
        // Clamp grid size to something that can actually divide the smaller room side.
        const minRoomSide = Math.max(1, Math.floor(Math.min(roomWidthInches || 0, roomDepthInches || 0)));
        const desired = (Number.isFinite(v) && v > 0) ? v : 6;
        const clamped = Math.max(1, Math.min(desired, minRoomSide));

        if (gridInput && Number(gridInput.value) !== clamped) {
            // Keep the UI in sync.
            gridInput.value = clamped;
        }

        return clamped;
    }

    function inchesToPx(inches) {
        return inches * scaleInchesToPx;
    }

    function pxToInches(px) {
        return px / scaleInchesToPx;
    }

    function snapPx(valuePx) {
        return Math.round(valuePx / gridPx) * gridPx;
    }

    function aabbOverlapPx(l1, t1, w1, h1, l2, t2, w2, h2) {
        return l1 < l2 + w2 && l2 < l1 + w1 && t1 < t2 + h2 && t2 < t1 + h1;
    }

    function getInventoryRectsForOverlap(excludeFabricObj) {
        if (!fabricCanvas) return [];
        return fabricCanvas.getObjects().filter(o => o && o.inventoryId && o !== excludeFabricObj).map(o => ({
            left: o.left,
            top: o.top,
            w: o.getScaledWidth(),
            h: o.getScaledHeight()
        }));
    }

    function hitsAnyInventory(left, top, w, h, others) {
        return others.some(r => aabbOverlapPx(left, top, w, h, r.left, r.top, r.w, r.h));
    }

    /** Widen the Fabric canvas so items can continue in a staging strip to the right of the stall. */
    function growCanvasWorkspaceToFitRightEdge(requiredRightPx) {
        if (!fabricCanvas || !canvasEl || gridPx <= 0) return;
        const margin = Math.max(gridPx * 2, 10);
        const needed = Math.ceil((requiredRightPx + margin) / gridPx) * gridPx;
        if (needed <= canvasWorkspaceWidthPx) return;

        canvasWorkspaceWidthPx = needed;
        workspacePadPx = Math.max(0, canvasWorkspaceWidthPx - roomWidthPx);
        canvasEl.width = canvasWorkspaceWidthPx;
        fabricCanvas.setDimensions({ width: canvasWorkspaceWidthPx, height: canvasWorkspaceHeightPx });
        try {
            fabricCanvas.calcOffset();
        } catch (_) {
            // ignore
        }
        drawRoomBoundaryAndGrid();
    }

    /** Taller canvas so items can continue in a staging strip below the stall. */
    function growCanvasWorkspaceToFitBottomEdge(requiredBottomPx) {
        if (!fabricCanvas || !canvasEl || gridPx <= 0) return;
        const margin = Math.max(gridPx * 2, 10);
        const needed = Math.ceil((requiredBottomPx + margin) / gridPx) * gridPx;
        if (needed <= canvasWorkspaceHeightPx) return;

        canvasWorkspaceHeightPx = needed;
        workspacePadYPx = Math.max(0, canvasWorkspaceHeightPx - roomDepthPx);
        canvasEl.height = canvasWorkspaceHeightPx;
        fabricCanvas.setDimensions({ width: canvasWorkspaceWidthPx, height: canvasWorkspaceHeightPx });
        try {
            fabricCanvas.calcOffset();
        } catch (_) {
            // ignore
        }
        drawRoomBoundaryAndGrid();
    }

    /** Ensure canvas is large enough before clamp/snap (e.g. saved layouts below or right of stall). */
    function ensureWorkspaceFitsRectPx(leftPx, topPx, wPx, hPx) {
        growCanvasWorkspaceToFitRightEdge(leftPx + wPx);
        growCanvasWorkspaceToFitBottomEdge(topPx + hPx);
    }

    /**
     * After clamp, if this rect overlaps another inventory item, find the first free grid slot:
     * scan inside the room, then staging to the right, then staging below, growing canvas as needed.
     */
    function resolveNonOverlappingGridPosition(rectObj, excludeFabricObj) {
        if (!fabricCanvas || !rectObj || gridPx <= 0) return;

        const w = rectObj.getScaledWidth();
        const h = rectObj.getScaledHeight();
        const others = getInventoryRectsForOverlap(excludeFabricObj);

        const maxLeftInRoom = roomWidthPx - w;
        const maxTopInRoom = roomDepthPx - h;
        const maxLeftCanvasNow = Math.max(roomWidthPx, canvasWorkspaceWidthPx - w);
        const maxTopCanvasNow = Math.max(roomDepthPx, canvasWorkspaceHeightPx - h);

        function clampTopInRoom(t) {
            let top = snapPx(t);
            if (maxTopInRoom >= 0) top = Math.max(0, Math.min(top, maxTopInRoom));
            else top = Math.max(maxTopInRoom, Math.min(top, 0));
            return top;
        }

        function clampLeftRoom(l) {
            let left = snapPx(l);
            if (maxLeftInRoom >= 0) left = Math.max(0, Math.min(left, maxLeftInRoom));
            else left = Math.max(maxLeftInRoom, Math.min(left, 0));
            return left;
        }

        function clampLeftToCanvas(lRaw) {
            let l = snapPx(lRaw);
            if (maxLeftInRoom >= 0) l = Math.max(0, Math.min(l, canvasWorkspaceWidthPx - w));
            else l = Math.max(maxLeftInRoom, Math.min(l, canvasWorkspaceWidthPx - w));
            return l;
        }

        let left = rectObj.left;
        let top = rectObj.top;

        left = snapPx(left);
        top = snapPx(top);
        if (maxLeftInRoom >= 0) left = Math.max(0, Math.min(left, maxLeftCanvasNow));
        else left = Math.max(maxLeftInRoom, Math.min(left, maxLeftCanvasNow));
        if (maxTopInRoom >= 0) top = Math.max(0, Math.min(top, maxTopCanvasNow));
        else top = Math.max(maxTopInRoom, Math.min(top, maxTopCanvasNow));

        if (!hitsAnyInventory(left, top, w, h, others)) {
            rectObj.set({ left, top });
            rectObj.setCoords();
            return;
        }

        const minLc = maxLeftInRoom >= 0 ? 0 : maxLeftInRoom;
        const maxLc = maxLeftInRoom >= 0 ? maxLeftInRoom : 0;
        const minTc = maxTopInRoom >= 0 ? 0 : maxTopInRoom;
        const maxTc = maxTopInRoom >= 0 ? maxTopInRoom : 0;

        for (let ty = minTc; ty <= maxTc + 1e-6; ty += gridPx) {
            for (let lx = minLc; lx <= maxLc + 1e-6; lx += gridPx) {
                const l = clampLeftRoom(lx);
                const t = clampTopInRoom(ty);
                if (!hitsAnyInventory(l, t, w, h, others)) {
                    rectObj.set({ left: l, top: t });
                    rectObj.setCoords();
                    return;
                }
            }
        }

        // Staging to the right of the stall (same row band as inside room height).
        const stripT0 = 0;
        const stripT1 = maxTopInRoom >= 0 ? maxTopInRoom : 0;
        const scanHorizPx = Math.min(12000, Math.max(
            roomWidthPx + 200 * gridPx,
            roomWidthPx + 60 * Math.max(w, gridPx)
        ));

        for (let ty = stripT0; ty <= stripT1 + 1e-6; ty += gridPx) {
            const t = clampTopInRoom(ty);
            for (let lx = roomWidthPx; lx <= scanHorizPx + w + 1e-6; lx += gridPx) {
                let l = snapPx(lx);
                if (l < roomWidthPx - 1e-6) continue;
                if (!hitsAnyInventory(l, t, w, h, others)) {
                    growCanvasWorkspaceToFitRightEdge(l + w);
                    growCanvasWorkspaceToFitBottomEdge(t + h);
                    rectObj.set({ left: l, top: t });
                    rectObj.setCoords();
                    return;
                }
            }
        }

        // Staging below the stall (full width of workspace).
        const scanVertPx = Math.min(12000, Math.max(
            roomDepthPx + 200 * gridPx,
            roomDepthPx + 60 * Math.max(h, gridPx)
        ));
        const scanBelowWidthPx = Math.min(12000, Math.max(
            canvasWorkspaceWidthPx + w,
            roomWidthPx + 200 * gridPx
        ));

        for (let ty = roomDepthPx; ty <= scanVertPx + h + 1e-6; ty += gridPx) {
            let t = snapPx(ty);
            if (t < roomDepthPx - 1e-6) continue;
            for (let lx = 0; lx <= scanBelowWidthPx + 1e-6; lx += gridPx) {
                const l = clampLeftToCanvas(lx);
                if (!hitsAnyInventory(l, t, w, h, others)) {
                    growCanvasWorkspaceToFitRightEdge(l + w);
                    growCanvasWorkspaceToFitBottomEdge(t + h);
                    rectObj.set({ left: l, top: t });
                    rectObj.setCoords();
                    return;
                }
            }
        }

        // Pack after rightmost occupied rect.
        let packLeft = roomWidthPx;
        others.forEach(r => {
            packLeft = Math.max(packLeft, r.left + r.w);
        });
        packLeft = snapPx(packLeft);
        if (packLeft < roomWidthPx) packLeft = roomWidthPx;
        let t0 = clampTopInRoom(stripT0);
        let guard = 0;
        while (guard < 400) {
            if (!hitsAnyInventory(packLeft, t0, w, h, others)) {
                growCanvasWorkspaceToFitRightEdge(packLeft + w);
                growCanvasWorkspaceToFitBottomEdge(t0 + h);
                rectObj.set({ left: packLeft, top: t0 });
                rectObj.setCoords();
                return;
            }
            packLeft += gridPx;
            guard++;
        }

        // Pack below lowest occupied rect.
        let packTop = roomDepthPx;
        others.forEach(r => {
            packTop = Math.max(packTop, r.top + r.h);
        });
        packTop = snapPx(packTop);
        if (packTop < roomDepthPx) packTop = roomDepthPx;
        guard = 0;
        let packLx = 0;
        while (guard < 400) {
            const l = clampLeftToCanvas(packLx);
            if (!hitsAnyInventory(l, packTop, w, h, others)) {
                growCanvasWorkspaceToFitRightEdge(l + w);
                growCanvasWorkspaceToFitBottomEdge(packTop + h);
                rectObj.set({ left: l, top: packTop });
                rectObj.setCoords();
                return;
            }
            packLx += gridPx;
            guard++;
        }

        rectObj.set({ left, top });
        rectObj.setCoords();
    }

    function clampAndSnapRect(rectObj) {
        if (!rectObj || !rectObj.left && rectObj.left !== 0) return;

        const objW = rectObj.getScaledWidth();
        const objH = rectObj.getScaledHeight();

        let left = snapPx(rectObj.left);
        let top = snapPx(rectObj.top);

        const maxLeftInRoom = roomWidthPx - objW;
        const maxTopInRoom = roomDepthPx - objH;
        const maxLeftCanvas = Math.max(roomWidthPx, canvasWorkspaceWidthPx - objW);
        const maxTopCanvas = Math.max(roomDepthPx, canvasWorkspaceHeightPx - objH);

        if (maxLeftInRoom >= 0) left = Math.max(0, Math.min(left, maxLeftCanvas));
        else left = Math.max(maxLeftInRoom, Math.min(left, maxLeftCanvas));

        if (maxTopInRoom >= 0) top = Math.max(0, Math.min(top, maxTopCanvas));
        else top = Math.max(maxTopInRoom, Math.min(top, maxTopCanvas));

        rectObj.set({ left, top });
        rectObj.setCoords();
    }

    function getCornerRadiusPx(wIn, dIn, isOversize) {
        const w = Number(wIn || 0);
        const d = Number(dIn || 0);
        const minSide = Math.min(w, d);
        const maxSide = Math.max(w, d);
        const rectWpx = inchesToPx(w);
        const rectHpx = inchesToPx(d);

        // UX heuristic: square-ish => more rounded, long-ish => less rounding.
        const squareiness = maxSide > 0 ? (minSide / maxSide) : 0; // 0..1
        let radiusIn = isOversize ? Math.min(0.7, 0.18 * minSide) : Math.min(0.9, 0.22 * minSide);
        if (squareiness >= 0.85) radiusIn = Math.min(isOversize ? 0.8 : 1.0, 0.28 * minSide);
        if (squareiness <= 0.55) radiusIn = Math.min(radiusIn, 0.45);

        const radiusPx = inchesToPx(radiusIn);
        return Math.max(0, Math.min(radiusPx, Math.floor(Math.min(rectWpx, rectHpx) / 2)));
    }

    function removeGhostRect() {
        if (!ghostRect) return;
        try {
            fabricCanvas && fabricCanvas.remove(ghostRect);
        } catch (_) {
            // ignore
        }
        ghostRect = null;
        if (fabricCanvas) fabricCanvas.requestRenderAll();
    }

    function updateGhostRect(itemData, xPx, yPx) {
        if (!itemData) return;
        const wIn = Number(itemData.widthInches || 0);
        const dIn = Number(itemData.depthInches || 0);
        if (wIn <= 0 || dIn <= 0) return;

        const isOversize = (wIn > roomWidthInches) || (dIn > roomDepthInches);
        const cornerRadiusPx = getCornerRadiusPx(wIn, dIn, isOversize);
        const rectW = inchesToPx(wIn);
        const rectH = inchesToPx(dIn);

        const fill = isOversize ? "rgba(255, 152, 0, 0.12)" : "rgba(8, 122, 235, 0.12)";
        const stroke = isOversize ? "#ff9800" : "#087AEB";
        const dash = isOversize ? [8, 4] : [2, 3];

        if (!ghostRect) {
            ghostRect = new fabric.Rect({
                left: xPx,
                top: yPx,
                width: rectW,
                height: rectH,
                originX: "left",
                originY: "top",
                rx: cornerRadiusPx,
                ry: cornerRadiusPx,
                fill,
                stroke,
                strokeDashArray: dash,
                strokeWidth: 2,
                selectable: false,
                evented: false,
                hasControls: false,
                lockScalingX: true,
                lockScalingY: true,
                lockRotation: true,
                strokeUniform: true
            });
            ghostRect.isGhostRect = true;
            fabricCanvas.add(ghostRect);
        } else {
            ghostRect.set({
                left: xPx,
                top: yPx,
                width: rectW,
                height: rectH,
                rx: cornerRadiusPx,
                ry: cornerRadiusPx,
                fill,
                stroke,
                strokeDashArray: dash
            });
        }

        clampAndSnapRect(ghostRect);
        fabricCanvas.bringToFront(ghostRect);
        fabricCanvas.requestRenderAll();
    }

    function serializeLayout() {
        const items = fabricCanvas
            .getObjects()
            .filter(o => o && o.inventoryId)
            .map(o => ({
                inventoryId: o.inventoryId,
                itemcode: o.itemcode || "",
                itemname: o.itemname || "",
                xInches: Math.round(pxToInches(o.left) * 100) / 100,
                yInches: Math.round(pxToInches(o.top) * 100) / 100,
                widthInches: o.widthInches,
                depthInches: o.depthInches
            }));

        const now = Date.now();
        if (!serializeLayout._lastLogTs || now - serializeLayout._lastLogTs > 4000) {
            serializeLayout._lastLogTs = now;
            dlog('serializeLayout ->', {
                placedItemCount: items.length,
                roomWidthInches,
                roomDepthInches,
                gridInches: getGridInches()
            });
        }

        return {
            room: {
                widthInches: roomWidthInches,
                depthInches: roomDepthInches,
                gridInches: getGridInches()
            },
            items: items
        };
    }

    function pushHistorySnapshot() {
        if (isRestoring || suppressHistory) return;

        const snapshotObj = serializeLayout();
        const snapshotJson = JSON.stringify(snapshotObj);

        const last = historyUndoStack.length > 0 ? historyUndoStack[historyUndoStack.length - 1] : null;
        if (last === snapshotJson) {
            // Avoid spamming logs on moves; only log occasionally.
            if (DEBUG && (!pushHistorySnapshot._lastNoChangeTs || (Date.now() - pushHistorySnapshot._lastNoChangeTs > 5000))) {
                pushHistorySnapshot._lastNoChangeTs = Date.now();
                dlog('pushHistorySnapshot skipped (no change)');
            }
            return;
        }

        historyUndoStack.push(snapshotJson);
        historyRedoStack = [];
        dlog('pushHistorySnapshot pushed:', {
            undoSize: historyUndoStack.length,
            redoSize: historyRedoStack.length,
            placedItemCount: (snapshotObj.items || []).length,
            snapshotJsonLength: snapshotJson.length
        });
        renderPreviews(snapshotObj);
    }

    function clearPlacedItems() {
        const items = fabricCanvas.getObjects().filter(o => o && o.inventoryId);
        dlog('clearPlacedItems removing:', items.length);
        items.forEach(o => fabricCanvas.remove(o));
    }

    function restoreFromSnapshot(snapshotJson) {
        if (!snapshotJson) return;
        let snapshotObj;
        try {
            snapshotObj = JSON.parse(snapshotJson);
        } catch (e) {
            derr('restoreFromSnapshot: JSON.parse failed:', e, {
                snapshotJsonType: typeof snapshotJson,
                snapshotJsonPreview: String(snapshotJson).slice(0, 200)
            });
            return;
        }

        dlog('restoreFromSnapshot ->', {
            room: snapshotObj && snapshotObj.room,
            itemsCount: Array.isArray(snapshotObj && snapshotObj.items) ? snapshotObj.items.length : 0
        });

        // Pixel-perfect: restore grid size before snapping/clamping objects.
        if (snapshotObj && snapshotObj.room && Number.isFinite(Number(snapshotObj.room.gridInches))) {
            const savedGrid = Number(snapshotObj.room.gridInches);
            // Keep same clamping semantics as getGridInches (grid cannot exceed room side).
            const minRoomSide = Math.max(1, Math.floor(Math.min(roomWidthInches || 0, roomDepthInches || 0)));
            const clampedGrid = Math.max(1, Math.min(savedGrid, minRoomSide));

            roomGridInches = clampedGrid;
            gridPx = roomGridInches * scaleInchesToPx;
            if (gridInput) gridInput.value = String(roomGridInches);
            drawRoomBoundaryAndGrid();
        }

        isRestoring = true;
        removeGhostRect();
        clearPlacedItems();

        const items = Array.isArray(snapshotObj.items) ? snapshotObj.items : [];
        items.forEach(item => {
            const wIn = Number(item.widthInches || 0);
            const dIn = Number(item.depthInches || 0);
            const xIn = Number(item.xInches || 0);
            const yIn = Number(item.yInches || 0);

            const rectW = inchesToPx(wIn);
            const rectH = inchesToPx(dIn);
            const leftPx = inchesToPx(xIn);
            const topPx = inchesToPx(yIn);
            ensureWorkspaceFitsRectPx(leftPx, topPx, rectW, rectH);
            const isOversize = (wIn > roomWidthInches) || (dIn > roomDepthInches);
            const cornerRadiusPx = getCornerRadiusPx(wIn, dIn, isOversize);
            const rect = new fabric.Rect({
                left: leftPx,
                top: topPx,
                width: rectW,
                height: rectH,
                originX: "left",
                originY: "top",
                rx: cornerRadiusPx,
                ry: cornerRadiusPx,
                fill: isOversize ? "rgba(255, 152, 0, 0.20)" : "rgba(0, 123, 255, 0.18)",
                stroke: isOversize ? "#ff9800" : "#087AEB",
                strokeDashArray: isOversize ? [8, 4] : undefined,
                strokeWidth: 2.5,
                strokeUniform: true,
                selectable: true,
                evented: true,
                hasControls: false,
                lockScalingX: true,
                lockScalingY: true,
                lockRotation: true
            });

            rect.inventoryId = item.inventoryId;
            rect.widthInches = wIn;
            rect.depthInches = dIn;
            rect.itemname = item.itemname || "";
            rect.itemcode = item.itemcode || "";

            clampAndSnapRect(rect);
            resolveNonOverlappingGridPosition(rect, null);
            fabricCanvas.add(rect);
        });

        isRestoring = false;
        reorderInventoryByDepth();
        fabricCanvas.requestRenderAll();
        renderPreviews(snapshotObj);
    }

    function roomDesignUndo() {
        if (historyUndoStack.length <= 1) return;
        dlog('roomDesignUndo clicked. undo stack len:', historyUndoStack.length, 'redo stack len:', historyRedoStack.length);
        const current = historyUndoStack.pop();
        historyRedoStack.push(current);
        const prev = historyUndoStack[historyUndoStack.length - 1];
        restoreFromSnapshot(prev);
    }

    function roomDesignRedo() {
        if (historyRedoStack.length === 0) return;
        dlog('roomDesignRedo clicked. undo stack len:', historyUndoStack.length, 'redo stack len:', historyRedoStack.length);
        const next = historyRedoStack.pop();
        historyUndoStack.push(next);
        restoreFromSnapshot(next);
    }

    function roomDesignDeleteSelected() {
        const active = fabricCanvas.getActiveObject();
        dlog('roomDesignDeleteSelected clicked. active:', active && {
            inventoryId: active.inventoryId,
            itemcode: active.itemcode,
            itemname: active.itemname,
            left: active.left,
            top: active.top,
            widthInches: active.widthInches,
            depthInches: active.depthInches
        });
        if (!active || !active.inventoryId) return;
        suppressHistory = true;
        fabricCanvas.remove(active);
        fabricCanvas.discardActiveObject();
        fabricCanvas.requestRenderAll();
        suppressHistory = false;
        pushHistorySnapshot();
    }

    function roomDesignClear() {
        dlog('roomDesignClear clicked.');
        suppressHistory = true;
        clearPlacedItems();
        fabricCanvas.discardActiveObject();
        fabricCanvas.requestRenderAll();
        suppressHistory = false;
        pushHistorySnapshot();
    }

    async function roomDesignSave() {
        const allocationId = design.bookingId;
        dlog('roomDesignSave clicked. bookingId/allocationId:', allocationId);
        if (!allocationId) {
            alert("Missing booking allocationId.");
            return;
        }

        const payload = {
            allocationId: allocationId,
            jsonLayout: JSON.stringify(serializeLayout())
        };
        dlog('roomDesignSave payload:', {
            allocationId: payload.allocationId,
            jsonLayoutLength: payload.jsonLayout.length
        });

        try {
            const res = await fetch(design.saveLayoutUrl || "/stalldesign/SaveLayout", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(payload)
            });
            dlog('roomDesignSave fetch completed. status:', res && res.status, 'ok:', res && res.ok);

            if (!res.ok) {
                const t = await res.text();
                derr('roomDesignSave non-OK response text:', t);
                alert(t || "Save failed.");
                return;
            }

            const data = await res.json().catch(() => ({}));
            dlog('roomDesignSave response json:', data);
            alert(data && data.value ? data.value : "Saved successfully.");
        } catch (e) {
            derr('roomDesignSave fetch error:', e);
            alert(e && e.message ? e.message : "Save failed.");
        }
    }

    // Expose required functions (used by inline onclick handlers).
    window.roomDesignUndo = roomDesignUndo;
    window.roomDesignRedo = roomDesignRedo;
    window.roomDesignDeleteSelected = roomDesignDeleteSelected;
    window.roomDesignSave = roomDesignSave;
    window.roomDesignClear = roomDesignClear;

    // Drag source from inventory panel.
    window.onInventoryDragStart = function (ev) {
        try {
            const target = ev.target.closest(".inventory-item");
            if (!target) return;

            const data = {
                inventoryId: target.getAttribute("data-inventory-id"),
                itemcode: target.getAttribute("data-itemcode"),
                itemname: target.getAttribute("data-itemname"),
                widthInches: Number(target.getAttribute("data-width-inches") || 0),
                depthInches: Number(target.getAttribute("data-depth-inches") || 0)
            };

            dlog('onInventoryDragStart data:', data);
            ev.dataTransfer.setData("text/plain", JSON.stringify(data));
        } catch (e) {
            derr('onInventoryDragStart failed:', e);
        }
    };

    function addRectForDrop(itemData, dropXpx, dropYpx) {
        const wIn = Number(itemData.widthInches || 0);
        const dIn = Number(itemData.depthInches || 0);
        if (wIn <= 0 || dIn <= 0) return;

        dlog('addRectForDrop:', {
            inventoryId: itemData.inventoryId,
            itemcode: itemData.itemcode,
            itemname: itemData.itemname,
            dropXpx,
            dropYpx,
            wIn,
            dIn
        });

        const rectW = inchesToPx(wIn);
        const rectH = inchesToPx(dIn);

        const isOversize = (wIn > roomWidthInches) || (dIn > roomDepthInches);
        const cornerRadiusPx = getCornerRadiusPx(wIn, dIn, isOversize);

        const rect = new fabric.Rect({
            left: dropXpx,
            top: dropYpx,
            width: rectW,
            height: rectH,
            originX: "left",
            originY: "top",
            rx: cornerRadiusPx,
            ry: cornerRadiusPx,
            fill: isOversize ? "rgba(255, 152, 0, 0.20)" : "rgba(0, 123, 255, 0.18)",
            stroke: isOversize ? "#ff9800" : "#087AEB",
            strokeDashArray: isOversize ? [8, 4] : undefined,
            strokeWidth: 2.5,
            strokeUniform: true,
            selectable: true,
            evented: true,
            hasControls: false,
            lockScalingX: true,
            lockScalingY: true,
            lockRotation: true
        });

        rect.inventoryId = itemData.inventoryId;
        rect.widthInches = wIn;
        rect.depthInches = dIn;
        rect.itemcode = itemData.itemcode || "";
        rect.itemname = itemData.itemname || "";

        clampAndSnapRect(rect);
        resolveNonOverlappingGridPosition(rect, null);

        fabricCanvas.add(rect);
        fabricCanvas.setActiveObject(rect);
        reorderInventoryByDepth();
        rect.setCoords();
        fabricCanvas.requestRenderAll();
        fabricCanvas.renderAll();

        // Store snapshot after object is placed.
        pushHistorySnapshot();
    }

    /** Isometric-style stacking: smaller (left+top) drawn behind, larger in front. */
    function reorderInventoryByDepth() {
        if (!fabricCanvas) return;
        const items = fabricCanvas.getObjects().filter(o => o && o.inventoryId);
        items.sort((a, b) => (a.left + a.top) - (b.left + b.top));
        items.forEach(o => fabricCanvas.bringToFront(o));
        if (ghostRect) fabricCanvas.bringToFront(ghostRect);
    }

    function drawRoomBoundaryAndGrid() {
        // Clear previous boundary/grid, but keep placed items.
        const boundaryAndGrid = fabricCanvas.getObjects().filter(o => o && (o.isRoomBoundary || o.isWorkspacePad));
        boundaryAndGrid.forEach(o => fabricCanvas.remove(o));

        const gridLines = fabricCanvas.getObjects().filter(o => o && o.isGridLine);
        gridLines.forEach(o => fabricCanvas.remove(o));

        dlog('drawRoomBoundaryAndGrid:', {
            roomWidthInches,
            roomDepthInches,
            roomWidthPx,
            roomDepthPx,
            roomGridInches,
            scaleInchesToPx,
            prevBoundaryCount: boundaryAndGrid.length,
            prevGridLinesCount: gridLines.length
        });

        const boundary = new fabric.Rect({
            left: 0,
            top: 0,
            width: roomWidthPx,
            height: roomDepthPx,
            originX: "left",
            originY: "top",
            fill: "rgba(0,0,0,0.02)",
            stroke: "#555",
            strokeWidth: 2.5,
            selectable: false,
            evented: false
        });
        boundary.isRoomBoundary = true;
        fabricCanvas.add(boundary);

        const padW = Math.max(0, canvasWorkspaceWidthPx - roomWidthPx);
        const padH = Math.max(0, canvasWorkspaceHeightPx - roomDepthPx);
        if (padW > 0) {
            const workspacePadRight = new fabric.Rect({
                left: roomWidthPx,
                top: 0,
                width: padW,
                height: roomDepthPx,
                originX: "left",
                originY: "top",
                fill: "rgba(0, 0, 0, 0.04)",
                stroke: "rgba(0,0,0,0.12)",
                strokeWidth: 1,
                strokeDashArray: [6, 4],
                selectable: false,
                evented: false
            });
            workspacePadRight.isWorkspacePad = true;
            fabricCanvas.add(workspacePadRight);
            fabricCanvas.sendToBack(workspacePadRight);
        }
        if (padH > 0) {
            const workspacePadBelow = new fabric.Rect({
                left: 0,
                top: roomDepthPx,
                width: canvasWorkspaceWidthPx,
                height: padH,
                originX: "left",
                originY: "top",
                fill: "rgba(0, 0, 0, 0.04)",
                stroke: "rgba(0,0,0,0.12)",
                strokeWidth: 1,
                strokeDashArray: [6, 4],
                selectable: false,
                evented: false
            });
            workspacePadBelow.isWorkspacePad = true;
            fabricCanvas.add(workspacePadBelow);
            fabricCanvas.sendToBack(workspacePadBelow);
        }

        // Draw grid for visual clarity (full workspace: stall + staging).
        gridPx = roomGridInches * scaleInchesToPx;
        if (gridPx > 0) {
            const lineColor = "rgba(0,0,0,0.10)";
            let xLines = 0;
            let yLines = 0;
            const gw = canvasWorkspaceWidthPx;
            const gh = canvasWorkspaceHeightPx;
            for (let x = 0; x <= gw + 0.001; x += gridPx) {
                const line = new fabric.Line([x, 0, x, gh], {
                    stroke: lineColor,
                    strokeWidth: 1.2,
                    selectable: false,
                    evented: false
                });
                line.isGridLine = true;
                fabricCanvas.add(line);
                xLines++;
            }
            for (let y = 0; y <= gh + 0.001; y += gridPx) {
                const line = new fabric.Line([0, y, gw, y], {
                    stroke: lineColor,
                    strokeWidth: 1.2,
                    selectable: false,
                    evented: false
                });
                line.isGridLine = true;
                fabricCanvas.add(line);
                yLines++;
            }

            dlog('grid lines drawn:', { xLines, yLines, gridPx });

            // Ensure grid stays behind all placed items.
            fabricCanvas.getObjects().forEach(o => {
                if (o && o.isGridLine) fabricCanvas.sendToBack(o);
            });
        }

        fabricCanvas.sendToBack(boundary);
        fabricCanvas.getObjects().forEach(o => {
            if (o && o.isWorkspacePad) fabricCanvas.sendToBack(o);
        });
        // Inventory above boundary/grid; order by depth so overlaps look consistent.
        reorderInventoryByDepth();
        fabricCanvas.requestRenderAll();
    }

    function updateSelectedLabel(obj) {
        if (!selectedItemLabel) return;
        if (!obj || !obj.inventoryId) {
            selectedItemLabel.textContent = "Drag items from the right panel into the room.";
            dlog('updateSelectedLabel cleared/placeholder.');
            return;
        }

        const name = obj.itemname || "";
        const code = obj.itemcode || "";
        selectedItemLabel.textContent = `${name || "Item"} (${code}) - ${obj.widthInches}in (W) × ${obj.depthInches}in (D)`;
        dlog('updateSelectedLabel updated:', {
            itemname: obj.itemname,
            itemcode: obj.itemcode,
            widthInches: obj.widthInches,
            depthInches: obj.depthInches
        });
    }

    function renderPreviewFromLayout(layoutObj) {
        // Lightweight isometric rendering (2D canvas), based on inches model.
        try {
            const previewItems = (layoutObj && Array.isArray(layoutObj.items)) ? layoutObj.items : [];
            dlog('renderPreviewFromLayout called:', {
                layoutItemsCount: previewItems.length,
                roomWidthInches,
                roomDepthInches,
                gridInches: layoutObj && layoutObj.room ? layoutObj.room.gridInches : undefined
            });
        } catch (e) {
            // ignore logging issues
        }

        previewCtx.clearRect(0, 0, previewEl.width, previewEl.height);

        const w = roomWidthInches;
        const d = roomDepthInches;
        if (w <= 0 || d <= 0) return;

        const items = (layoutObj && Array.isArray(layoutObj.items)) ? layoutObj.items : [];
        let wDraw = w;
        let dDraw = d;
        items.forEach(item => {
            const x = Number(item.xInches || 0);
            const y = Number(item.yInches || 0);
            const iw = Number(item.widthInches || 0);
            const id = Number(item.depthInches || 0);
            if (iw <= 0 || id <= 0) return;
            wDraw = Math.max(wDraw, x + iw);
            dDraw = Math.max(dDraw, y + id);
        });

        const maxSum = wDraw + dDraw;
        const tileW = Math.max(1, previewEl.width / (maxSum * 1.5 + 10));
        const tileH = tileW * 0.5;

        const baseX = previewEl.width / 2;
        const baseY = 25;

        function point(xIn, yIn) {
            return {
                x: baseX + (xIn - yIn) * tileW,
                y: baseY + (xIn + yIn) * tileH
            };
        }

        function polygon(points) {
            previewCtx.beginPath();
            previewCtx.moveTo(points[0].x, points[0].y);
            for (let i = 1; i < points.length; i++) previewCtx.lineTo(points[i].x, points[i].y);
            previewCtx.closePath();
        }

        // Workspace (room + staging) dashed outline when extended past stall.
        if (wDraw > w + 0.01 || dDraw > d + 0.01) {
            const outerTop = [
                point(0, 0),
                point(wDraw, 0),
                point(wDraw, dDraw),
                point(0, dDraw)
            ];
            previewCtx.strokeStyle = "rgba(0,0,0,0.22)";
            previewCtx.lineWidth = 1.5;
            previewCtx.setLineDash([6, 4]);
            polygon(outerTop);
            previewCtx.stroke();
            previewCtx.setLineDash([]);
        }

        // Stall (allocated room) outline.
        const roomTop = [
            point(0, 0),
            point(w, 0),
            point(w, d),
            point(0, d)
        ];
        previewCtx.strokeStyle = "rgba(0,0,0,0.45)";
        previewCtx.lineWidth = 2;
        polygon(roomTop);
        previewCtx.stroke();

        const DEFAULT_HEIGHT_INCHES = 12; // no height info in masters; this is a visual-only preview.
        const heightOff = DEFAULT_HEIGHT_INCHES * tileH * 0.9;
        // Painter's algorithm: far items (smaller x+y) first.
        items.sort((a, b) => (Number(a.xInches || 0) + Number(a.yInches || 0)) - (Number(b.xInches || 0) + Number(b.yInches || 0)));

        items.forEach(item => {
            const x = Number(item.xInches || 0);
            const y = Number(item.yInches || 0);
            const iw = Number(item.widthInches || 0);
            const id = Number(item.depthInches || 0);
            if (iw <= 0 || id <= 0) return;

            const top = [
                point(x, y),
                point(x + iw, y),
                point(x + iw, y + id),
                point(x, y + id)
            ];
            const bottom = top.map(p => ({ x: p.x, y: p.y + heightOff }));

            // Top face
            previewCtx.fillStyle = "rgba(0,123,255,0.25)";
            previewCtx.strokeStyle = "rgba(0,123,255,0.8)";
            previewCtx.lineWidth = 1.5;
            polygon(top);
            previewCtx.fill();
            previewCtx.stroke();

            // Side faces
            const sideColors = [
                "rgba(0,0,0,0.12)",
                "rgba(0,0,0,0.18)",
                "rgba(0,0,0,0.22)",
                "rgba(0,0,0,0.16)"
            ];
            const sides = [
                [top[0], top[1], bottom[1], bottom[0]],
                [top[1], top[2], bottom[2], bottom[1]],
                [top[2], top[3], bottom[3], bottom[2]],
                [top[3], top[0], bottom[0], bottom[3]]
            ];
            sides.forEach((poly, idx) => {
                previewCtx.fillStyle = sideColors[idx];
                polygon(poly);
                previewCtx.fill();
            });
        });
    }

    function initCanvas() {
        // If dims are not available, still render an empty canvas to avoid hard errors.
        roomWidthInches = Number(design.roomWidthInches || 0);
        roomDepthInches = Number(design.roomDepthInches || 0);

        if (roomWidthInches <= 0 || roomDepthInches <= 0) {
            roomWidthInches = roomWidthInches > 0 ? roomWidthInches : 1;
            roomDepthInches = roomDepthInches > 0 ? roomDepthInches : 1;
        }

        // Scale so room + horizontal and vertical staging strips fit the pixel budget.
        const effectiveWidthInches = roomWidthInches + stagingStripInches;
        const effectiveHeightInches = roomDepthInches + stagingStripInchesY;
        scaleInchesToPx = Math.min(
            baseCanvasWidthPx / effectiveWidthInches,
            baseCanvasHeightPx / effectiveHeightInches
        );
        roomWidthPx = Math.round(roomWidthInches * scaleInchesToPx);
        roomDepthPx = Math.round(roomDepthInches * scaleInchesToPx);
        workspacePadPx = Math.round(stagingStripInches * scaleInchesToPx);
        workspacePadYPx = Math.round(stagingStripInchesY * scaleInchesToPx);
        canvasWorkspaceWidthPx = roomWidthPx + workspacePadPx;
        canvasWorkspaceHeightPx = roomDepthPx + workspacePadYPx;

        canvasEl.width = canvasWorkspaceWidthPx;
        canvasEl.height = canvasWorkspaceHeightPx;

        fabricCanvas = new fabric.Canvas(canvasEl, {
            selection: true,
            preserveObjectStacking: true
        });

        dlog('initCanvas computed sizes:', {
            roomWidthInches,
            roomDepthInches,
            scaleInchesToPx,
            roomWidthPx,
            roomDepthPx,
            initialGridInches: getGridInches(),
            canvasSize: { w: canvasEl.width, h: canvasEl.height },
            workspacePadPx,
            workspacePadYPx,
            canvasWorkspaceWidthPx,
            canvasWorkspaceHeightPx
        });

        // Room boundary + grid.
        roomGridInches = getGridInches();
        gridPx = roomGridInches * scaleInchesToPx;
        drawRoomBoundaryAndGrid();

        // Fabric event hooks.
        let lastMoveLogTs = 0;
        let lastMouseUpLogTs = 0;

        fabricCanvas.on("object:moving", function (e) {
            if (isRestoring) return;
            moveDirty = true;
            clampAndSnapRect(e.target);

            if (DEBUG) {
                const now = Date.now();
                if (now - lastMoveLogTs > 1000) {
                    lastMoveLogTs = now;
                    dlog('fabric object:moving (throttled)', {
                        inventoryId: e && e.target ? e.target.inventoryId : null,
                        itemcode: e && e.target ? e.target.itemcode : null,
                        left: e && e.target ? e.target.left : null,
                        top: e && e.target ? e.target.top : null
                    });
                }
            }
        });

        fabricCanvas.on("mouse:up", function () {
            if (isRestoring) return;
            if (moveDirty) {
                moveDirty = false;
                if (DEBUG) {
                    const now = Date.now();
                    if (now - lastMouseUpLogTs > 500) {
                        lastMouseUpLogTs = now;
                        dlog('fabric mouse:up after move -> pushing snapshot. undo len:', historyUndoStack.length);
                    }
                }
                const moved = fabricCanvas.getActiveObject();
                if (moved && moved.inventoryId) {
                    clampAndSnapRect(moved);
                    resolveNonOverlappingGridPosition(moved, moved);
                }
                reorderInventoryByDepth();
                pushHistorySnapshot();
            }
        });

        fabricCanvas.on("object:added", function (e) {
            if (isRestoring) return;
            // `addRectForDrop` already pushes history. Avoid double push.
            // For safety, we push only when object is an item (inventoryId exists).
            if (e && e.target && e.target.inventoryId) {
                // Snapshot is pushed by addRectForDrop or mouse:up.
                dlog('fabric object:added inventory item:', {
                    inventoryId: e.target.inventoryId,
                    itemcode: e.target.itemcode,
                    itemname: e.target.itemname,
                    left: e.target.left,
                    top: e.target.top,
                    wIn: e.target.widthInches,
                    dIn: e.target.depthInches
                });
            }
        });

        fabricCanvas.on("object:removed", function () {
            if (isRestoring || suppressHistory) return;
            dlog('fabric object:removed. now placed objects:', fabricCanvas.getObjects().filter(o => o && o.inventoryId).length);
            pushHistorySnapshot();
        });

        fabricCanvas.on("selection:created", function (e) {
            const obj = e.selected && e.selected.length ? e.selected[0] : null;
            dlog('selection:created', obj && { inventoryId: obj.inventoryId, itemcode: obj.itemcode, itemname: obj.itemname });
            updateSelectedLabel(obj);
        });
        fabricCanvas.on("selection:updated", function (e) {
            const obj = e.selected && e.selected.length ? e.selected[0] : null;
            dlog('selection:updated', obj && { inventoryId: obj.inventoryId, itemcode: obj.itemcode, itemname: obj.itemname });
            updateSelectedLabel(obj);
        });
        fabricCanvas.on("selection:cleared", function () {
            dlog('selection:cleared');
            updateSelectedLabel(null);
        });

        // HTML5 drag/drop into the canvas.
        const dropRootEl = canvasEl.parentElement || canvasEl;

        function handleCanvasDrop(ev, where) {
            ev.preventDefault();
            // Remove ghost preview when actual drop happens.
            removeGhostRect();

            if (DEBUG) {
                try {
                    const types = ev.dataTransfer && ev.dataTransfer.types ? Array.from(ev.dataTransfer.types) : [];
                    dlog('handleCanvasDrop:', where, {
                        dropTargetTag: ev.target && ev.target.tagName,
                        dropTargetId: ev.target && ev.target.id,
                        clientX: ev.clientX,
                        clientY: ev.clientY,
                        elementFromPointTag: document.elementFromPoint(ev.clientX, ev.clientY)?.tagName,
                        dataTransferTypes: types
                    });
                } catch (_) {
                    // ignore
                }
            }

            const dataStr = ev.dataTransfer.getData("text/plain");
            dlog('canvas drop event. dataStr length:', dataStr ? dataStr.length : 0);
            if (!dataStr) return;

            let itemData;
            try {
                itemData = JSON.parse(dataStr);
            } catch (e) {
                derr('canvas drop JSON.parse failed:', e, 'dataStr:', dataStr);
                return;
            }
            dlog('canvas drop parsed itemData:', itemData);

            const rect = canvasEl.getBoundingClientRect();
            const x = ev.clientX - rect.left;
            const y = ev.clientY - rect.top;
            dlog('canvas drop coordinates (px relative to canvas):', { x, y });

            addRectForDrop(itemData, x, y);
        }

        canvasEl.addEventListener("dragenter", function (ev) {
            if (!DEBUG) return;
            // throttled by timestamp
            const now = Date.now();
            if (!canvasEl._dragEnterTs || now - canvasEl._dragEnterTs > 1500) {
                canvasEl._dragEnterTs = now;
                dlog('canvas dragenter:', {
                    clientX: ev.clientX,
                    clientY: ev.clientY,
                    targetTag: ev.target && ev.target.tagName
                });
            }
        });

        canvasEl.addEventListener("dragover", function (ev) {
            if (DEBUG) {
                const now = Date.now();
                if (!canvasEl._dragOverTs || now - canvasEl._dragOverTs > 1500) {
                    canvasEl._dragOverTs = now;
                    const elAt = (() => {
                        try {
                            return document.elementFromPoint(ev.clientX, ev.clientY);
                        } catch (_) {
                            return null;
                        }
                    })();
                    dlog('canvas dragover (throttled):', {
                        clientX: ev.clientX,
                        clientY: ev.clientY,
                        dragEventTargetTag: ev.target && ev.target.tagName,
                        elementFromPointTag: elAt && elAt.tagName,
                        elementFromPointId: elAt && elAt.id,
                        elementFromPointClass: elAt && elAt.className
                    });
                }
            }

            // UX: show a snap-aligned ghost preview while dragging.
            const now = Date.now();
            if (!canvasEl._ghostUpdateTs || now - canvasEl._ghostUpdateTs > 60) {
                canvasEl._ghostUpdateTs = now;
                try {
                    const dataStr = ev.dataTransfer && ev.dataTransfer.getData ? ev.dataTransfer.getData("text/plain") : "";
                    if (dataStr) {
                        const itemData = JSON.parse(dataStr);
                        const rect = canvasEl.getBoundingClientRect();
                        const x = ev.clientX - rect.left;
                        const y = ev.clientY - rect.top;
                        updateGhostRect(itemData, x, y);
                    } else {
                        removeGhostRect();
                    }
                } catch (_) {
                    removeGhostRect();
                }
            }
            ev.preventDefault();
        });

        canvasEl.addEventListener("dragleave", function (ev) {
            // Always remove ghost on drag leave.
            removeGhostRect();
            if (!DEBUG) return;
            const now = Date.now();
            if (!canvasEl._dragLeaveTs || now - canvasEl._dragLeaveTs > 2000) {
                canvasEl._dragLeaveTs = now;
                dlog('canvas dragleave:', {
                    clientX: ev.clientX,
                    clientY: ev.clientY,
                    targetTag: ev.target && ev.target.tagName
                });
            }
        });

        canvasEl.addEventListener("drop", function (ev) {
            handleCanvasDrop(ev, 'canvas');
        });

        // Fallback: if something overlays the canvas during drop, we still want to place
        // items based on the canvas coordinates.
        dropRootEl.addEventListener("drop", function (ev) {
            if (ev.target === canvasEl) return; // canvas handler will handle it
            if (DEBUG) dlog('dropRootEl received drop (fallback).', { targetTag: ev.target && ev.target.tagName });
            handleCanvasDrop(ev, 'dropRootFallback');
        });

        // Grid configuration changes.
        if (gridInput) {
            gridInput.addEventListener("change", function () {
                roomGridInches = getGridInches();
                gridPx = roomGridInches * scaleInchesToPx;
                dlog('gridInput change -> re-snap', { roomGridInches, gridPx });
                drawRoomBoundaryAndGrid();

                // Re-apply snapping with the new grid.
                suppressHistory = true;
                const placed = fabricCanvas.getObjects().filter(o => o && o.inventoryId);
                dlog('gridInput change: placed inventory items:', placed.length);
                placed.forEach(o => {
                    clampAndSnapRect(o);
                    resolveNonOverlappingGridPosition(o, o);
                });
                suppressHistory = false;

                fabricCanvas.requestRenderAll();
                pushHistorySnapshot();
            });
        }
    }

    function loadInitialLayout() {
        const saved = design.savedLayoutJson || "";
        if (!saved) {
            dlog('loadInitialLayout: no savedLayoutJson present; starting blank.');
            return;
        }
        dlog('loadInitialLayout: savedLayoutJson detected. length:', typeof saved === 'string' ? saved.length : null, 'type:', typeof saved);

        try {
            const layoutObj = JSON.parse(saved);
            if (!layoutObj || !Array.isArray(layoutObj.items)) return;

            // Pixel-perfect: restore grid size before snapping/clamping objects.
            if (layoutObj.room && Number.isFinite(Number(layoutObj.room.gridInches))) {
                const savedGrid = Number(layoutObj.room.gridInches);
                const minRoomSide = Math.max(1, Math.floor(Math.min(roomWidthInches || 0, roomDepthInches || 0)));
                const clampedGrid = Math.max(1, Math.min(savedGrid, minRoomSide));

                roomGridInches = clampedGrid;
                gridPx = roomGridInches * scaleInchesToPx;
                if (gridInput) gridInput.value = String(roomGridInches);
                drawRoomBoundaryAndGrid();
            }

            dlog('loadInitialLayout: parsed layoutObj:', {
                hasRoom: !!layoutObj.room,
                itemsCount: layoutObj.items.length,
                room: layoutObj.room
            });

            isRestoring = true;
            removeGhostRect();
            // Clear any accidentally-added items.
            clearPlacedItems();

            layoutObj.items.forEach(item => {
                const wIn = Number(item.widthInches || 0);
                const dIn = Number(item.depthInches || 0);
                const xIn = Number(item.xInches || 0);
                const yIn = Number(item.yInches || 0);

                if (wIn <= 0 || dIn <= 0) return;

                const rectW = inchesToPx(wIn);
                const rectH = inchesToPx(dIn);
                const leftPx = inchesToPx(xIn);
                const topPx = inchesToPx(yIn);
                ensureWorkspaceFitsRectPx(leftPx, topPx, rectW, rectH);
                const isOversize = (wIn > roomWidthInches) || (dIn > roomDepthInches);
                const cornerRadiusPx = getCornerRadiusPx(wIn, dIn, isOversize);
                const rect = new fabric.Rect({
                    left: leftPx,
                    top: topPx,
                    width: rectW,
                    height: rectH,
                    originX: "left",
                    originY: "top",
                    rx: cornerRadiusPx,
                    ry: cornerRadiusPx,
                    fill: isOversize ? "rgba(255, 152, 0, 0.20)" : "rgba(0, 123, 255, 0.18)",
                    stroke: isOversize ? "#ff9800" : "#087AEB",
                    strokeDashArray: isOversize ? [8, 4] : undefined,
                    strokeWidth: 2.5,
                    strokeUniform: true,
                    selectable: true,
                    evented: true,
                    hasControls: false,
                    lockScalingX: true,
                    lockScalingY: true,
                    lockRotation: true
                });

                rect.inventoryId = item.inventoryId;
                rect.widthInches = wIn;
                rect.depthInches = dIn;
                rect.itemname = item.itemname || "";
                rect.itemcode = item.itemcode || "";

                clampAndSnapRect(rect);
                resolveNonOverlappingGridPosition(rect, null);
                fabricCanvas.add(rect);

                if (DEBUG && (!rect.inventoryId || !rect.widthInches || !rect.depthInches)) {
                    derr('loadInitialLayout: suspicious item data:', item);
                }
            });

            reorderInventoryByDepth();
            fabricCanvas.requestRenderAll();
            fabricCanvas.renderAll();
            isRestoring = false;

            // Initialize undo stack with the restored layout.
            historyUndoStack = [JSON.stringify(serializeLayout())];
            historyRedoStack = [];
            renderPreviews(layoutObj);
        } catch (e) {
            derr('loadInitialLayout: JSON.parse failed. Error:', e, {
                savedType: typeof saved,
                savedPreview: String(saved).slice(0, 400)
            });
            // If parsing fails, just start blank.
        }
    }

    // Main init
    dlog('Main init starting...');
    try {
        initCanvas();

        // Initial undo state should be the current blank layout.
        historyUndoStack = [JSON.stringify(serializeLayout())];
        historyRedoStack = [];
        dlog('After initCanvas: placed inventory items:', fabricCanvas.getObjects().filter(o => o && o.inventoryId).length);
        dlog('After setting initial history: undo len:', historyUndoStack.length, 'redo len:', historyRedoStack.length);

        // Load previously saved objects (if any).
        loadInitialLayout();

        // Initial preview.
        renderPreviews(serializeLayout());
        dlog('Final render complete. preview should show based on current layout.');
    } catch (e) {
        derr('Main init failed (initCanvas / restore / render):', e);
    }
})();

