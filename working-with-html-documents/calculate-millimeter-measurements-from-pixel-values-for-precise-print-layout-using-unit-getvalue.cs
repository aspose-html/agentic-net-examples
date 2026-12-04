// Calculate millimeter measurements from pixel values for precise print layout using Unit.GetValue.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Predefined pixel values
            double widthPixels = 800;
            double heightPixels = 600;

            // Convert pixels to millimeters using Aspose.Html.Drawing.Unit
            var widthLength = Aspose.Html.Drawing.Unit.FromPixels(widthPixels);
            var heightLength = Aspose.Html.Drawing.Unit.FromPixels(heightPixels);

            double widthMillimeters = widthLength.GetValue(Aspose.Html.Drawing.UnitType.Mm);
            double heightMillimeters = heightLength.GetValue(Aspose.Html.Drawing.UnitType.Mm);

            Console.WriteLine($"Width: {widthPixels} px = {widthMillimeters:F2} mm");
            Console.WriteLine($"Height: {heightPixels} px = {heightMillimeters:F2} mm");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}