using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        var shapes = new List<Dictionary<string, double>>
        {
            new Dictionary<string, double> { { "type", 1 }, { "radius", 5 } },
            new Dictionary<string, double> { { "type", 2 }, { "side", 5 } },
            new Dictionary<string, double> { { "type", 3 }, { "width", 4 }, { "height", 6 } },
            new Dictionary<string, double> { { "type", 4 }, { "a", 3 }, { "b", 4 }, { "c", 5 } }
        };

        foreach (var s in shapes)
        {
            double area = 0, peri = 0;
            if (s["type"] == 1)
            {
                area = 3.14 * s["radius"] * s["radius"];
                peri = 2 * 3.14 * s["radius"];
                Console.WriteLine($"Circle area: {area} peri: {peri}");
            }
            else if (s["type"] == 2)
            {
                area = s["side"] * s["side"];
                peri = 4 * s["side"];
                Console.WriteLine($"Square area: {area} peri: {peri}");
            }
            else if (s["type"] == 3)
            {
                area = s["width"] * s["height"];
                peri = 2 * (s["width"] + s["height"]);
                Console.WriteLine($"Rect area: {area} peri: {peri}");
            }
            else if (s["type"] == 4)
            {
                double sp = (s["a"] + s["b"] + s["c"]) / 2;
                area = Math.Sqrt(sp * (sp - s["a"]) * (sp - s["b"]) * (sp - s["c"]));
                peri = s["a"] + s["b"] + s["c"];
                Console.WriteLine($"Triangle area: {area} peri: {peri}");
            }
        }
    }
}
