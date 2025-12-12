# This is a shape processor that does everything in one go
import math

class ShapeProcessor:
    def process(self, shapes):
        # Loop thru all shps and calc stuff
        for shp in shapes:
            if shp['type'] == 'circle':
                r = shp['r']  # radius
                area = 3.14 * r * r
                peri = 2 * 3.14 * r
                print('Circle area: ' + str(area) + ' peri: ' + str(peri))
            elif shp['type'] == 'square':
                s = shp['s']  # side
                area = s * s
                peri = 4 * s
                print('Square area: ' + str(area) + ' peri: ' + str(peri))
            elif shp['type'] == 'rect':
                l = shp['l']  # length
                w = shp['w']  # width
                area = l * w
                peri = 2 * l + 2 * w
                print('Rect area: ' + str(area) + ' peri: ' + str(peri))
            elif shp['type'] == 'triangle':
                a = shp['a']  # side1
                b = shp['b']  # side2
                c = shp['c']  # side3
                # Semi-perimeter calc
                sp = (a + b + c) / 2
                # Area with Heron's
                area = math.sqrt(sp * (sp - a) * (sp - b) * (sp - c))
                peri = a + b + c
                print('Triangle area: ' + str(area) + ' peri: ' + str(peri))
            # Could add more but this is enough

# Main part to run it
if __name__ == "__main__":
    # Hard-coded shps for testing
    shapes = [
        {'type': 'circle', 'r': 5},
        {'type': 'square', 's': 5},
        {'type': 'rect', 'l': 6, 'w': 4},
        {'type': 'triangle', 'a': 3, 'b': 4, 'c': 5}
    ]
    proc = ShapeProcessor()
    proc.process(shapes)