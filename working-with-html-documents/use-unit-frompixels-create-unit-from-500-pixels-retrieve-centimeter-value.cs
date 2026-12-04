// Use Unit.FromPixels to create a unit from 500 pixels and retrieve its centimeter value.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a Length unit from 500 pixels
            Aspose.Html.Drawing.Length length = Aspose.Html.Drawing.Unit.FromPixels(500);

            // Retrieve the value in centimeters
            double centimeters = length.GetValue(Aspose.Html.Drawing.UnitType.Cm);

            // Output the result
            Console.WriteLine($"500 pixels = {centimeters} cm");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}