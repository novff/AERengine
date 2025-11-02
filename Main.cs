using System;
using AERengine.Core;

namespace AERengine;

public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("===========================================");
        Console.WriteLine("  AERengine - Minecraft Voxel Game Clone  ");
        Console.WriteLine("===========================================");
        Console.WriteLine();

        try
        {
            Engine engine = new Engine();
            engine.Initialize(1280, 720, "AERengine - Voxel Game");
            engine.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
            Console.WriteLine(ex.StackTrace);
        }

        Console.WriteLine();
        Console.WriteLine("Thanks for playing!");
    }
}
    