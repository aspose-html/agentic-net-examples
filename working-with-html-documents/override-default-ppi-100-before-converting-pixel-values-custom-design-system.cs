// Override default PPI to 100 before converting pixel values for a custom design system.

using System;

class Program
{
    static void Main()
    {
        try
        {
            double pixels = 200.0;
            double customDpi = 100.0;
            double inches = pixels / customDpi;
            Aspose.Html.Drawing.Length length = Aspose.Html.Drawing.Length.FromInches(inches);
            Console.WriteLine($"Pixels: {pixels}, PPI: {customDpi}, Inches: {inches:F4}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}