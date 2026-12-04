// Create a Color from Gray 0.75 using FromGray and save its RGB hex string to a JSON file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Create a gray color with intensity 0.75
            var color = Aspose.Html.Drawing.Color.FromGray(0.75f);
            // Get its RGB hex representation
            string hex = color.ToRgbHexString();

            // Prepare JSON content
            var jsonObject = new { hex = hex };
            string json = JsonSerializer.Serialize(jsonObject);

            // Save JSON to file
            string outputPath = "color.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Color {hex} saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}