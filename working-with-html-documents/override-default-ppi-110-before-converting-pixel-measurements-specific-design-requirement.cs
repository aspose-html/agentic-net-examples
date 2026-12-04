// Override default PPI to 110 before converting pixel measurements for a specific design requirement.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample pixel value
            double pixels = 250.0;
            // Override default PPI with custom value
            double customPpi = 110.0;
            // Convert pixels to inches using the custom PPI
            double inches = pixels / customPpi;
            // Create a Length object from inches
            Aspose.Html.Drawing.Length length = Aspose.Html.Drawing.Length.FromInches(inches);
            // Output results
            System.Console.WriteLine($"Pixels: {pixels}, Custom PPI: {customPpi}, Inches: {inches:F4}");
            System.Console.WriteLine($"Length (in inches): {length.GetValue(Aspose.Html.Drawing.UnitType.In):F4}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}