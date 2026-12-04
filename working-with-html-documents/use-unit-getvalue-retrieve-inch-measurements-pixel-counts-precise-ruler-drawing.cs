// Use Unit.GetValue to retrieve inch measurements from pixel counts for precise ruler drawing.

using System;

class Program
{
    static void Main()
    {
        try
        {
            double widthPixels = 1920;
            double heightPixels = 1080;

            // Convert pixel counts to inches using Unit.GetValue
            var widthLength = Aspose.Html.Drawing.Unit.FromPixels(widthPixels);
            var heightLength = Aspose.Html.Drawing.Unit.FromPixels(heightPixels);

            double widthInches = widthLength.GetValue(Aspose.Html.Drawing.UnitType.In);
            double heightInches = heightLength.GetValue(Aspose.Html.Drawing.UnitType.In);

            Console.WriteLine($"Width: {widthPixels} px => {widthInches:F4} inches");
            Console.WriteLine($"Height: {heightPixels} px => {heightInches:F4} inches");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}