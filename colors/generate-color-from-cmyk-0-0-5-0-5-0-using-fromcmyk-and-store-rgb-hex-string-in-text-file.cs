// Generate a Color from CMYK (0,0.5,0.5,0) with FromCmyk and store its RGB hex string in a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            var color = Aspose.Html.Drawing.Color.FromCmyk(0f, 0.5f, 0.5f, 0f);
            string hex = color.ToRgbHexString();
            string outputPath = "color_hex.txt";
            File.WriteAllText(outputPath, hex);
            Console.WriteLine($"RGB hex string saved to {outputPath}: {hex}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}