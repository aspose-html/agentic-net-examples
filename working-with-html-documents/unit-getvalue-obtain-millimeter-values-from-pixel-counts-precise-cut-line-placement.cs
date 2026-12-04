// Use Unit.GetValue to obtain millimeter values from pixel counts for precise cut‑line placement.

using System;

class Program
{
    static void Main()
    {
        try
        {
            const double ppi = 96.0;

            // Sample pixel values for cut‑line placement
            double widthPixels = 800;
            double heightPixels = 600;

            // Convert pixels to millimeters
            double widthMillimeters = (widthPixels / ppi) * 25.4;
            double heightMillimeters = (heightPixels / ppi) * 25.4;

            Console.WriteLine($"Width: {widthMillimeters:F2} mm");
            Console.WriteLine($"Height: {heightMillimeters:F2} mm");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}