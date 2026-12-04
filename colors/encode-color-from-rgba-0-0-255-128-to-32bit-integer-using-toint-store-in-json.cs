// Encode a Color created from FromRgba(0,0,255,128) to 32-bit integer using ToInt and store integer in a JSON file.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Create a color with RGBA (0, 0, 255, 128)
            Color color = Color.FromRgba(0f, 0f, 255f, 128f);
            // Encode to 32‑bit integer
            int intValue = color.ToInt();

            // Serialize the integer to JSON
            string json = JsonSerializer.Serialize(intValue, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);

            // Store JSON in a file
            string outputPath = "color.json";
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"JSON saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}