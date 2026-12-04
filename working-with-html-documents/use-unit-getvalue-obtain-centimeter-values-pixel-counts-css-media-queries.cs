// Use Unit.GetValue to obtain centimeter values from pixel counts for CSS media queries.

using System;

class Program
{
    static void Main()
    {
        try
        {
            double widthPixels = 800;
            double heightPixels = 600;

            // Convert pixel values to centimeters using Unit.GetValue
            var widthUnit = Aspose.Html.Drawing.Unit.FromPixels(widthPixels);
            var heightUnit = Aspose.Html.Drawing.Unit.FromPixels(heightPixels);
            double widthCentimeters = widthUnit.GetValue(Aspose.Html.Drawing.UnitType.Cm);
            double heightCentimeters = heightUnit.GetValue(Aspose.Html.Drawing.UnitType.Cm);

            System.Console.WriteLine($"Width: {widthPixels}px = {widthCentimeters:F2} cm");
            System.Console.WriteLine($"Height: {heightPixels}px = {heightCentimeters:F2} cm");

            // Example CSS media query using the computed centimeter values
            string cssMediaQuery = $"@media (min-width: {widthCentimeters:F2}cm) {{ body {{ background-color: lightblue; }} }}";
            System.Console.WriteLine("Generated CSS media query:");
            System.Console.WriteLine(cssMediaQuery);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}