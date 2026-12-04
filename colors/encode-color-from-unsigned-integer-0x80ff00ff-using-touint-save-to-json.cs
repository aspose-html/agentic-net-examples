// Encode a Color created from unsigned integer 0x80FF00FF using ToUint and save the value in a JSON file.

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
            // Original unsigned integer representing a color (ARGB)
            uint originalValue = 0x80FF00FF;

            // Create a Color from the unsigned integer
            Color color = Color.FromUint(originalValue);

            // Encode the Color back to an unsigned integer
            uint encodedValue = color.ToUint();

            // Prepare the result object for JSON serialization
            var result = new { Value = encodedValue };

            // Serialize to JSON with indentation
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Define output file path
            string outputPath = "color.json";

            // Write JSON to file
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Color value saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}