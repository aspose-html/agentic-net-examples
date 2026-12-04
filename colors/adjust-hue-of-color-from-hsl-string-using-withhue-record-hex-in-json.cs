// Adjust hue of a Color from string "hsl(120,50%,50%)" using WithHue and record hex string in a JSON file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Parse the original HSL color string
            Aspose.Html.Drawing.Color originalColor = Aspose.Html.Drawing.Color.FromString("hsl(120,50%,50%)");

            // Adjust the hue (example: change to 240 degrees)
            Aspose.Html.Drawing.Color adjustedColor = originalColor.WithHue(240f);

            // Get the hex representation
            string hexString = adjustedColor.ToRgbHexString();

            // Prepare JSON content
            var result = new { Hex = hexString };
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText("color.json", json);

            Console.WriteLine("Hex color saved to color.json:");
            Console.WriteLine(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}