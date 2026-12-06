using System;

namespace CrosshairXTool;

public static class ReticleMath
{
    public static void Main(string[] args)
    {
        int w = 1920, h = 1080, gap = 2;
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (args[i] == "--width") int.TryParse(args[++i], out w);
            else if (args[i] == "--height") int.TryParse(args[++i], out h);
            else if (args[i] == "--gap") int.TryParse(args[++i], out gap);
        }
        Console.WriteLine($"crosshair-x | center=({w / 2},{h / 2}) | gap={gap}px | outline=1px | mode=borderless");
    }
}
