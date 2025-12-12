using System;

// This is a shape processor that does everything in one go
public class ShapeProcessor
{
    public void Process(List<Dictionary<string, double>> shapes)
    {
        // Loop thru all shps and calc stuff
        foreach (var shp in shapes)
        {
            string type = shp.ContainsKey("type") ? shp["type"].ToString() : "";
            if (type == "circle")
            {
                double r = shp["r"];  // radius
                double area = 3.14 * r * r;
                double peri = 2 * 3.14 * r;
                Console.WriteLine("Circle area: " + area + " peri: " + peri);
            }
            else if (type == "square")
            {
                double s = shp["s"];  // side
                double area = s * s;
                double peri = 4 * s;
                Console.WriteLine("Square area: " + area + " peri: " + peri);
            }
            else if (type == "rect")
            {
                double l = shp["l"];  // length
                double w = shp["w"];  // width
                double area = l * w;
                double peri = 2 * l + 2 * w;
                Console.WriteLine("Rect area: " + area + " peri: " + peri);
            }
            else if (type == "triangle")
            {
                double a = shp["a"];  // side1
                double b = shp["b"];  // side2
                double c = shp["c"];  // side3
                // Semi-perimeter calc
                double sp = (a + b + c) / 2;
                // Area with Heron's
                double area = Math.Sqrt(sp * (sp - a) * (sp - b) * (sp - c));
                double peri = a + b + c;
                Console.WriteLine("Triangle area: " + area + " peri: " + peri);
            }
            // Could add more but this is enough
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Hard-coded shps for testing
        var shapes = new List<Dictionary<string, double>>
        {
            new Dictionary<string, double> { {"type", 0}, {"r", 5} },  // type as string hack, but bad
            new Dictionary<string, double> { {"type", 0}, {"s", 5} },
            new Dictionary<string, double> { {"type", 0}, {"l", 6}, {"w", 4} },
            new Dictionary<string, double> { {"type", 0}, {"a", 3}, {"b", 4}, {"c", 5} }
        };
        // Fix type hack
        shapes[0]["type"] = "circle"; shapes[1]["type"] = "square"; shapes[2]["type"] = "rect"; shapes[3]["type"] = "triangle";
        var proc = new ShapeProcessor();
        proc.Process(shapes);
    }
}