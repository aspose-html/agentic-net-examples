// Encode a yellow Color to a 32-bit integer using ToInt and save integer value in a JSON file.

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
            // Create a yellow color using Aspose.Html.Drawing.Color
            Color yellow = Color.FromString("yellow");

            // Encode the color to a 32-bit integer
            int colorInt = yellow.ToInt();

            // Serialize the integer to JSON with indentation
            string json = JsonSerializer.Serialize(colorInt, new JsonSerializerOptions { WriteIndented = true });

            // Save the JSON to a file
            const string outputPath = "color.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Yellow color encoded as integer {colorInt} and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}