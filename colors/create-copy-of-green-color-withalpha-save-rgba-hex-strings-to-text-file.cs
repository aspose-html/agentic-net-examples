// Create a copy of a green Color using WithAlpha and save RGBA hex strings to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a green color using Aspose.Html.Drawing.Color
            Aspose.Html.Drawing.Color green = Aspose.Html.Drawing.Color.FromString("green");
            // Create a copy with modified alpha (e.g., 50% opacity)
            Aspose.Html.Drawing.Color greenWithAlpha = green.WithAlpha(0.5f);
            // Get RGBA hex strings
            string greenHex = green.ToRgbaHexString();
            string greenWithAlphaHex = greenWithAlpha.ToRgbaHexString();
            // Prepare output lines
            string[] lines = new string[]
            {
                $"Green: {greenHex}",
                $"Green with Alpha: {greenWithAlphaHex}"
            };
            // Define output file path
            string outputPath = "colors.txt";
            // Write to the text file
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"RGBA hex strings saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}