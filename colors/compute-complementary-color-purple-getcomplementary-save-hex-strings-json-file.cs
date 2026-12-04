// Compute the complementary color of a purple Color with GetComplementary and save hex strings to a JSON file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Create a purple color using Aspose.Html.Drawing.Color
            Aspose.Html.Drawing.Color purple = Aspose.Html.Drawing.Color.FromString("purple");

            // Compute the complementary color
            Aspose.Html.Drawing.Color complementary = purple.GetComplementary();

            // Prepare data for JSON
            var colorInfo = new
            {
                Original = purple.ToRgbHexString(),
                Complementary = complementary.ToRgbHexString()
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(colorInfo, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            string outputPath = "color_complement.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Complementary color saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}