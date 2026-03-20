var canvas = new fabric.Canvas('canvas');

// Rectangle
function addRectangle() {
    var rect = new fabric.Rect({
        left: 100,
        top: 100,
        fill: 'blue',
        width: 100,
        height: 60
    });

    canvas.add(rect);
}

// Circle
function addCircle() {
    var circle = new fabric.Circle({
        left: 150,
        top: 150,
        radius: 40,
        fill: 'green'
    });

    canvas.add(circle);
}

// Text
function addText() {
    var text = new fabric.Textbox('Edit text', {
        left: 200,
        top: 200,
        fontSize: 20
    });

    canvas.add(text);
}

// Delete selected object
function deleteObject() {
    var active = canvas.getActiveObject();
    if (active) {
        canvas.remove(active);
    }
}

// Save canvas JSON
function saveCanvas() {

    var json = JSON.stringify(canvas.toJSON());

    fetch('/Canvas/Save', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: json
    })
        .then(r => r.json())
        .then(d => alert("Saved"));
}