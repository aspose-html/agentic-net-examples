// Use Unit.FromPixels to create units for both width and height, then retrieve point values for each.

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

            double widthPoints = widthUnit.GetValue(Aspose.Html.Drawing.UnitType.Pt);
            double heightPoints = heightUnit.GetValue(Aspose.Html.Drawing.UnitType.Pt);

            Console.WriteLine($"Width in points: {widthPoints}");
            Console.WriteLine($"Height in points: {heightPoints}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}