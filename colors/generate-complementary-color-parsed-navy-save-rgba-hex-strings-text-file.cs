// Generate complementary color for Color parsed from "navy" and save RGBA hex strings to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Parse the named color "navy"
            var originalColor = Aspose.Html.Drawing.Color.FromString("navy");

            // Get RGBA components (float values in range 0..1)
            float r = originalColor.Red;
            float g = originalColor.Green;
            float b = originalColor.Blue;
            float a = originalColor.Alpha;

            // Compute complementary color (invert RGB, keep alpha)
            float compR = 1.0f - r;
            float compG = 1.0f - g;
            float compB = 1.0f - b;

            var complementaryColor = Aspose.Html.Drawing.Color.FromRgba(compR, compG, compB, a);

            // Get RGBA hex strings
            string originalHex = originalColor.ToRgbaHexString();
            string complementaryHex = complementaryColor.ToRgbaHexString();

            // Prepare output lines
            string[] lines = new[]
            {
                $"Original (navy): {originalHex}",
                $"Complementary: {complementaryHex}"
            };

            // Save to a text file
            string outputPath = "colors.txt";
            File.WriteAllLines(outputPath, lines);

            Console.WriteLine($"Colors saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}