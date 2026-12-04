// Override the default 96 PPI value to 120 before converting pixel dimensions to inches.

using System;

class Program
{
    static void Main()
    {
        try
        {
            double pixels = 240.0;
            const double ppi = 120.0;
            double inches = pixels / ppi;
            Aspose.Html.Drawing.Length length = Aspose.Html.Drawing.Length.FromInches(inches);
            System.Console.WriteLine($"Pixels: {pixels}, PPI: {ppi}, Inches: {inches:F4}");
            System.Console.WriteLine($"Length (inches): {length.GetValue(Aspose.Html.Drawing.UnitType.In):F4}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}