// Set PixelsPerInch to 96 for default conversion, then temporarily change to 144 for specific tasks.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Default conversion using 96 PPI
            const double defaultPpi = 96.0;
            double pixels = 200.0;
            double millimeters = (pixels / defaultPpi) * 25.4;
            Console.WriteLine($"Pixel: {pixels} = {millimeters:F2} mm (using {defaultPpi} PPI)");

            // Temporary conversion using 144 PPI
            const double temporaryPpi = 144.0;
            double tempMillimeters = (pixels / temporaryPpi) * 25.4;
            Console.WriteLine($"Pixel: {pixels} = {tempMillimeters:F2} mm (using {temporaryPpi} PPI)");

            // Example with width and height conversion at default PPI
            double widthPixels = 800.0;
            double heightPixels = 600.0;
            double widthMillimeters = (widthPixels / defaultPpi) * 25.4;
            double heightMillimeters = (heightPixels / defaultPpi) * 25.4;
            Console.WriteLine($"Width: {widthMillimeters:F2} mm");
            Console.WriteLine($"Height: {heightMillimeters:F2} mm");

            // Example converting pixels to inches using default PPI
            double inches = pixels / defaultPpi;
            Aspose.Html.Drawing.Length length = Aspose.Html.Drawing.Length.FromInches(inches);
            Console.WriteLine($"Pixels: {pixels}, PPI: {defaultPpi}, Inches: {inches:F4}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}