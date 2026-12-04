// Create a Color from HSV components (0.5,0.8,0.9) using FromHsv and write its RGB hex string to a file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a color from HSV components (Hue, Saturation, Value)
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromHsv(0.5f, 0.8f, 0.9f);
            // Get the RGB hex representation
            string hex = color.ToRgbHexString();
            // Write the hex string to a file
            string outputPath = "color.txt";
            File.WriteAllText(outputPath, hex);
            Console.WriteLine($"RGB hex string saved to '{outputPath}': {hex}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}