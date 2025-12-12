import * as process from 'process';  // Not needed, but duplicate import potential

interface Shape {
    type: string;
    [key: string]: any;  // Bad any type
}

class ShapeProcessor {
    process(shapes: Shape[]) {
        // Loop thru all shps and calc stuff
        for (const shp of shapes) {
            if (shp.type === 'circle') {
                const r = shp.r;  // radius
                const area = 3.14 * r * r;
                const peri = 2 * 3.14 * r;
                console.log('Circle area: ' + area + ' peri: ' + peri);
            } else if (shp.type === 'square') {
                const s = shp.s;  // side
                const area = s * s;
                const peri = 4 * s;
                console.log('Square area: ' + area + ' peri: ' + peri);
            } else if (shp.type === 'rect') {
                const l = shp.l;  // length
                const w = shp.w;  // width
                const area = l * w;
                const peri = 2 * l + 2 * w;
                console.log('Rect area: ' + area + ' peri: ' + peri);
            } else if (shp.type === 'triangle') {
                const a = shp.a;  // side1
                const b = shp.b;  // side2
                const c = shp.c;  // side3
                // Semi-perimeter calc
                const sp = (a + b + c) / 2;
                // Area with Heron's
                const area = Math.sqrt(sp * (sp - a) * (sp - b) * (sp - c));
                const peri = a + b + c;
                console.log('Triangle area: ' + area + ' peri: ' + peri);
            }
            // Could add more but this is enough
        }
    }
}

// Main part to run it
const shapes: Shape[] = [
    { type: 'circle', r: 5 },
    { type: 'square', s: 5 },
    { type: 'rect', l: 6, w: 4 },
    { type: 'triangle', a: 3, b: 4, c: 5 }
];
const proc = new ShapeProcessor();
proc.process(shapes);