// Use WithAlpha to set opacity on a Color and save the resulting RGBA hex string to a file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a base color (red)
            Aspose.Html.Drawing.Color baseColor = Aspose.Html.Drawing.Color.FromRgb(255f, 0f, 0f);
            // Apply 50% opacity using WithAlpha
            Aspose.Html.Drawing.Color colorWithAlpha = baseColor.WithAlpha(0.5f);
            // Get the RGBA hex representation
            string rgbaHex = colorWithAlpha.ToRgbaHexString();
            // Save the hex string to a file
            string outputPath = "color_rgba.txt";
            File.WriteAllText(outputPath, rgbaHex);
            Console.WriteLine($"RGBA hex string saved to '{outputPath}': {rgbaHex}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}