/* Stall room design editor
 * - Fabric.js based drag-only placement (no resize/rotate)
 * - Snap-to-grid (configurable in inches)
 * - Undo/Redo using serialized layout snapshots
 * - Lightweight isometric 3D preview (2D canvas) based on the same inches model
 */

(function () {
    const design = window.stallRoomDesign || {};

    const canvasEl = document.getElementById("roomCanvas");
    const previewEl = document.getElementById("preview3d");
    const gridInput = document.getElementById("gridInchesInput");
    const selectedItemLabel = document.getElementById("selectedItemLabel");

    if (!canvasEl || !previewEl) {
        // Page might be partially loaded.
        return;
    }

    let fabricCanvas = null;
    let previewCtx = previewEl.getContext("2d");

    const baseCanvasWidthPx = 900;
    const baseCanvasHeightPx = 500;

    let roomWidthInches = Number(design.roomWidthInches || 0);
    let roomDepthInches = Number(design.roomDepthInches || 0);

    let scaleInchesToPx = 1; // computed from room size
    let roomWidthPx = 0;
    let roomDepthPx = 0;

    let roomGridInches = Number(design.gridInches || (gridInput ? gridInput.value : 6));
    let gridPx = 1;

    let isRestoring = false;
    let suppressHistory = false;
    let historyUndoStack = [];
    let historyRedoStack = [];

    // Used to avoid pushing dozens of snapshots while dragging.
    let moveDirty = false;

    function getGridInches() {
        const v = Number(gridInput && gridInput.value ? gridInput.value : roomGridInches);
        return Number.isFinite(v) && v > 0 ? v : 6;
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

    function clampAndSnapRect(rectObj) {
        if (!rectObj || !rectObj.left && rectObj.left !== 0) return;

        const objW = rectObj.getScaledWidth();
        const objH = rectObj.getScaledHeight();

        let left = rectObj.left;
        let top = rectObj.top;

        left = Math.max(0, Math.min(left, roomWidthPx - objW));
        top = Math.max(0, Math.min(top, roomDepthPx - objH));

        left = snapPx(left);
        top = snapPx(top);

        left = Math.max(0, Math.min(left, roomWidthPx - objW));
        top = Math.max(0, Math.min(top, roomDepthPx - objH));

        rectObj.set({ left, top });
        rectObj.setCoords();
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
        if (last === snapshotJson) return;

        historyUndoStack.push(snapshotJson);
        historyRedoStack = [];
        renderPreviewFromLayout(snapshotObj);
    }

    function clearPlacedItems() {
        const items = fabricCanvas.getObjects().filter(o => o && o.inventoryId);
        items.forEach(o => fabricCanvas.remove(o));
    }

    function restoreFromSnapshot(snapshotJson) {
        if (!snapshotJson) return;
        const snapshotObj = JSON.parse(snapshotJson);

        isRestoring = true;
        clearPlacedItems();

        const items = Array.isArray(snapshotObj.items) ? snapshotObj.items : [];
        items.forEach(item => {
            const wIn = Number(item.widthInches || 0);
            const dIn = Number(item.depthInches || 0);
            const xIn = Number(item.xInches || 0);
            const yIn = Number(item.yInches || 0);

            const rectW = inchesToPx(wIn);
            const rectH = inchesToPx(dIn);
            const rect = new fabric.Rect({
                left: inchesToPx(xIn),
                top: inchesToPx(yIn),
                width: rectW,
                height: rectH,
                originX: "left",
                originY: "top",
                fill: "rgba(0, 123, 255, 0.35)",
                stroke: "#007bff",
                strokeWidth: 2,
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
            fabricCanvas.add(rect);
        });

        isRestoring = false;
        fabricCanvas.requestRenderAll();
        renderPreviewFromLayout(snapshotObj);
    }

    function roomDesignUndo() {
        if (historyUndoStack.length <= 1) return;
        const current = historyUndoStack.pop();
        historyRedoStack.push(current);
        const prev = historyUndoStack[historyUndoStack.length - 1];
        restoreFromSnapshot(prev);
    }

    function roomDesignRedo() {
        if (historyRedoStack.length === 0) return;
        const next = historyRedoStack.pop();
        historyUndoStack.push(next);
        restoreFromSnapshot(next);
    }

    function roomDesignDeleteSelected() {
        const active = fabricCanvas.getActiveObject();
        if (!active || !active.inventoryId) return;
        suppressHistory = true;
        fabricCanvas.remove(active);
        fabricCanvas.discardActiveObject();
        fabricCanvas.requestRenderAll();
        suppressHistory = false;
        pushHistorySnapshot();
    }

    function roomDesignClear() {
        suppressHistory = true;
        clearPlacedItems();
        fabricCanvas.discardActiveObject();
        fabricCanvas.requestRenderAll();
        suppressHistory = false;
        pushHistorySnapshot();
    }

    async function roomDesignSave() {
        const allocationId = design.bookingId;
        if (!allocationId) {
            alert("Missing booking allocationId.");
            return;
        }

        const payload = {
            allocationId: allocationId,
            jsonLayout: JSON.stringify(serializeLayout())
        };

        try {
            const res = await fetch("/stalldesign/SaveLayout", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(payload)
            });

            if (!res.ok) {
                const t = await res.text();
                alert(t || "Save failed.");
                return;
            }

            const data = await res.json().catch(() => ({}));
            alert(data && data.value ? data.value : "Saved successfully.");
        } catch (e) {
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

            ev.dataTransfer.setData("text/plain", JSON.stringify(data));
        } catch (e) {
            // ignore
        }
    };

    function addRectForDrop(itemData, dropXpx, dropYpx) {
        const wIn = Number(itemData.widthInches || 0);
        const dIn = Number(itemData.depthInches || 0);
        if (wIn <= 0 || dIn <= 0) return;

        const rectW = inchesToPx(wIn);
        const rectH = inchesToPx(dIn);

        const rect = new fabric.Rect({
            left: dropXpx,
            top: dropYpx,
            width: rectW,
            height: rectH,
            originX: "left",
            originY: "top",
            fill: "rgba(0, 123, 255, 0.35)",
            stroke: "#007bff",
            strokeWidth: 2,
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

        fabricCanvas.add(rect);
        fabricCanvas.setActiveObject(rect);
        fabricCanvas.requestRenderAll();

        // Store snapshot after object is placed.
        pushHistorySnapshot();
    }

    function drawRoomBoundaryAndGrid() {
        // Clear previous boundary/grid, but keep placed items.
        const boundaryAndGrid = fabricCanvas.getObjects().filter(o => o && o.isRoomBoundary);
        boundaryAndGrid.forEach(o => fabricCanvas.remove(o));

        const gridLines = fabricCanvas.getObjects().filter(o => o && o.isGridLine);
        gridLines.forEach(o => fabricCanvas.remove(o));

        const boundary = new fabric.Rect({
            left: 0,
            top: 0,
            width: roomWidthPx,
            height: roomDepthPx,
            originX: "left",
            originY: "top",
            fill: "rgba(0,0,0,0)",
            stroke: "#333",
            strokeWidth: 2,
            selectable: false,
            evented: false
        });
        boundary.isRoomBoundary = true;
        fabricCanvas.add(boundary);

        // Draw grid for visual clarity.
        gridPx = roomGridInches * scaleInchesToPx;
        if (gridPx > 0) {
            const lineColor = "rgba(0,0,0,0.08)";
            for (let x = 0; x <= roomWidthPx + 0.001; x += gridPx) {
                const line = new fabric.Line([x, 0, x, roomDepthPx], {
                    stroke: lineColor,
                    strokeWidth: 1,
                    selectable: false,
                    evented: false
                });
                line.isGridLine = true;
                fabricCanvas.add(line);
            }
            for (let y = 0; y <= roomDepthPx + 0.001; y += gridPx) {
                const line = new fabric.Line([0, y, roomWidthPx, y], {
                    stroke: lineColor,
                    strokeWidth: 1,
                    selectable: false,
                    evented: false
                });
                line.isGridLine = true;
                fabricCanvas.add(line);
            }

            // Ensure grid stays behind all placed items.
            fabricCanvas.getObjects().forEach(o => {
                if (o && o.isGridLine) fabricCanvas.sendToBack(o);
            });
        }

        fabricCanvas.sendToBack(boundary);
        fabricCanvas.requestRenderAll();
    }

    function updateSelectedLabel(obj) {
        if (!selectedItemLabel) return;
        if (!obj || !obj.inventoryId) {
            selectedItemLabel.textContent = "Drag items from the right panel into the room.";
            return;
        }

        const name = obj.itemname || "";
        const code = obj.itemcode || "";
        selectedItemLabel.textContent = `${name || "Item"} (${code}) - ${obj.widthInches}in (W) × ${obj.depthInches}in (D)`;
    }

    function renderPreviewFromLayout(layoutObj) {
        // Lightweight isometric rendering (2D canvas), based on inches model.
        previewCtx.clearRect(0, 0, previewEl.width, previewEl.height);

        const w = roomWidthInches;
        const d = roomDepthInches;
        if (w <= 0 || d <= 0) return;

        const maxSum = w + d;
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

        // Draw floor (room) outline.
        const roomTop = [
            point(0, 0),
            point(w, 0),
            point(w, d),
            point(0, d)
        ];
        previewCtx.strokeStyle = "rgba(0,0,0,0.4)";
        previewCtx.lineWidth = 2;
        polygon(roomTop);
        previewCtx.stroke();

        const DEFAULT_HEIGHT_INCHES = 12; // no height info in masters; this is a visual-only preview.
        const heightOff = DEFAULT_HEIGHT_INCHES * tileH * 0.9;

        const items = (layoutObj && Array.isArray(layoutObj.items)) ? layoutObj.items : [];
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

        scaleInchesToPx = Math.min(baseCanvasWidthPx / roomWidthInches, baseCanvasHeightPx / roomDepthInches);
        roomWidthPx = Math.round(roomWidthInches * scaleInchesToPx);
        roomDepthPx = Math.round(roomDepthInches * scaleInchesToPx);

        canvasEl.width = roomWidthPx;
        canvasEl.height = roomDepthPx;

        fabricCanvas = new fabric.Canvas(canvasEl, {
            selection: true,
            preserveObjectStacking: true
        });

        // Room boundary + grid.
        roomGridInches = getGridInches();
        gridPx = roomGridInches * scaleInchesToPx;
        drawRoomBoundaryAndGrid();

        // Fabric event hooks.
        fabricCanvas.on("object:moving", function (e) {
            if (isRestoring) return;
            moveDirty = true;
            clampAndSnapRect(e.target);
        });

        fabricCanvas.on("mouse:up", function () {
            if (isRestoring) return;
            if (moveDirty) {
                moveDirty = false;
                pushHistorySnapshot();
            }
        });

        fabricCanvas.on("object:added", function (e) {
            if (isRestoring) return;
            // `addRectForDrop` already pushes history. Avoid double push.
            // For safety, we push only when object is an item (inventoryId exists).
            if (e && e.target && e.target.inventoryId) {
                // Snapshot is pushed by addRectForDrop or mouse:up.
            }
        });

        fabricCanvas.on("object:removed", function () {
            if (isRestoring || suppressHistory) return;
            pushHistorySnapshot();
        });

        fabricCanvas.on("selection:created", function (e) {
            updateSelectedLabel(e.selected && e.selected.length ? e.selected[0] : null);
        });
        fabricCanvas.on("selection:updated", function (e) {
            updateSelectedLabel(e.selected && e.selected.length ? e.selected[0] : null);
        });
        fabricCanvas.on("selection:cleared", function () {
            updateSelectedLabel(null);
        });

        // HTML5 drag/drop into the canvas.
        canvasEl.addEventListener("dragover", function (ev) {
            ev.preventDefault();
        });

        canvasEl.addEventListener("drop", function (ev) {
            ev.preventDefault();
            const dataStr = ev.dataTransfer.getData("text/plain");
            if (!dataStr) return;

            const itemData = JSON.parse(dataStr);
            const rect = canvasEl.getBoundingClientRect();
            const x = ev.clientX - rect.left;
            const y = ev.clientY - rect.top;

            addRectForDrop(itemData, x, y);
        });

        // Grid configuration changes.
        if (gridInput) {
            gridInput.addEventListener("change", function () {
                roomGridInches = getGridInches();
                gridPx = roomGridInches * scaleInchesToPx;
                drawRoomBoundaryAndGrid();

                // Re-apply snapping with the new grid.
                suppressHistory = true;
                fabricCanvas.getObjects()
                    .filter(o => o && o.inventoryId)
                    .forEach(o => clampAndSnapRect(o));
                suppressHistory = false;

                fabricCanvas.requestRenderAll();
                pushHistorySnapshot();
            });
        }
    }

    function loadInitialLayout() {
        const saved = design.savedLayoutJson || "";
        if (!saved) return;

        try {
            const layoutObj = JSON.parse(saved);
            if (!layoutObj || !Array.isArray(layoutObj.items)) return;

            isRestoring = true;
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
                const rect = new fabric.Rect({
                    left: inchesToPx(xIn),
                    top: inchesToPx(yIn),
                    width: rectW,
                    height: rectH,
                    originX: "left",
                    originY: "top",
                    fill: "rgba(0, 123, 255, 0.35)",
                    stroke: "#007bff",
                    strokeWidth: 2,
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
                fabricCanvas.add(rect);
            });

            fabricCanvas.requestRenderAll();
            isRestoring = false;

            // Initialize undo stack with the restored layout.
            historyUndoStack = [JSON.stringify(serializeLayout())];
            historyRedoStack = [];
            renderPreviewFromLayout(layoutObj);
        } catch (e) {
            // If parsing fails, just start blank.
        }
    }

    // Main init
    initCanvas();

    // Initial undo state should be the current blank layout.
    historyUndoStack = [JSON.stringify(serializeLayout())];
    historyRedoStack = [];

    // Load previously saved objects (if any).
    loadInitialLayout();

    // Initial preview.
    renderPreviewFromLayout(serializeLayout());
})();

