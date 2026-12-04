// Create an HTML Color from unsigned encoding 0xFF112233 with Color.FromUint and write ToRgbHexString to a local text report.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a color from unsigned integer encoding
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromUint(0xFF112233u);
            // Get the RGB hex string representation
            string rgbHex = color.ToRgbHexString();

            // Write the result to a local text report
            string reportPath = "color_report.txt";
            File.WriteAllText(reportPath, $"RGB Hex: {rgbHex}");

            Console.WriteLine($"Color report written to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}