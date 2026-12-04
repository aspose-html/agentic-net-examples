// Use Unit.FromPixels to instantiate units for both width and height, then retrieve millimeter values.

using System;

class Program
{
    static void Main()
    {
        try
        {
            double widthPixels = 800;
            double heightPixels = 600;

            var widthUnit = Aspose.Html.Drawing.Unit.FromPixels(widthPixels);
            var heightUnit = Aspose.Html.Drawing.Unit.FromPixels(heightPixels);

            double widthMillimeters = widthUnit.GetValue(Aspose.Html.Drawing.UnitType.Mm);
            double heightMillimeters = heightUnit.GetValue(Aspose.Html.Drawing.UnitType.Mm);

            Console.WriteLine($"Width: {widthMillimeters:F2} mm");
            Console.WriteLine($"Height: {heightMillimeters:F2} mm");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}