using System;
using System.Runtime.InteropServices;
using System.Threading;

/// <summary>
/// MouseCircle — moves the mouse in a circle every N seconds.
/// Usage: dotnet run [intervalSeconds] [radius] [steps]
///   intervalSeconds  How often to run a full circle (default: 3)
///   radius           Circle radius in pixels       (default: 100)
///   steps            Smoothness of the circle      (default: 60)
/// Press Ctrl+C to exit.
/// </summary>
class MouseCircle
{
    [DllImport("user32.dll")]
    static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    static extern bool GetCursorPos(out POINT lpPoint);

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT { public int X; public int Y; }

    static void Main(string[] args)
    {
        int intervalSec = args.Length > 0 && int.TryParse(args[0], out int i) ? i : 3;
        int radius      = args.Length > 1 && int.TryParse(args[1], out int r) ? r : 100;
        int steps       = args.Length > 2 && int.TryParse(args[2], out int s) ? s : 60;

        Console.WriteLine($"MouseCircle started — interval: {intervalSec}s | radius: {radius}px | steps: {steps}");
        Console.WriteLine("Press Ctrl+C to stop.\n");

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = false;
            Console.WriteLine("\nStopped.");
        };

        while (true)
        {
            // Wait the interval before each circle
            Thread.Sleep(intervalSec * 1000);

            // Capture current position as the circle center
            GetCursorPos(out POINT center);
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Drawing circle around ({center.X}, {center.Y})");

            int delayPerStep = (intervalSec * 1000) / steps; // spread motion over the interval? 
            // Actually: animate the circle quickly, then wait. Adjust as you like.
            delayPerStep = Math.Max(10, 1000 / steps); // ~1 second total for the circle

            for (int step = 0; step <= steps; step++)
            {
                double angle = 2 * Math.PI * step / steps;
                int x = center.X + (int)(radius * Math.Cos(angle));
                int y = center.Y + (int)(radius * Math.Sin(angle));
                SetCursorPos(x, y);
                Thread.Sleep(delayPerStep);
            }

            // Return to center after each circle
            SetCursorPos(center.X, center.Y);
        }
    }
}
