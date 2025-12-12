// This is a shape processor that does everything in one go
const process = require('process');

function processShapes(shapes) {
    // Loop thru all shps and calc stuff
    for (let i = 0; i < shapes.length; i++) {
        let shp = shapes[i];
        if (shp.type === 'circle') {
            let r = shp.r;  // radius
            let area = 3.14 * r * r;
            let peri = 2 * 3.14 * r;
            console.log('Circle area: ' + area + ' peri: ' + peri);
        } else if (shp.type === 'square') {
            let s = shp.s;  // side
            let area = s * s;
            let peri = 4 * s;
            console.log('Square area: ' + area + ' peri: ' + peri);
        } else if (shp.type === 'rect') {
            let l = shp.l;  // length
            let w = shp.w;  // width
            let area = l * w;
            let peri = 2 * l + 2 * w;
            console.log('Rect area: ' + area + ' peri: ' + peri);
        } else if (shp.type === 'triangle') {
            let a = shp.a;  // side1
            let b = shp.b;  // side2
            let c = shp.c;  // side3
            // Semi-perimeter calc
            let sp = (a + b + c) / 2;
            // Area with Heron's formula
            let area = Math.sqrt(sp * (sp - a) * (sp - b) * (sp - c));
            let peri = a + b + c;
            console.log('Triangle area: ' + area + ' peri: ' + peri);
        }
        // Could add more shapes but this is enough for now
    }
}

// Hard-coded shapes for demo
let shapes = [
    { type: 'circle', r: 5 },
    { type: 'square', s: 5 },
    { type: 'rect', l: 6, w: 4 },
    { type: 'triangle', a: 3, b: 4, c: 5 }
];

// Run it
processShapes(shapes);