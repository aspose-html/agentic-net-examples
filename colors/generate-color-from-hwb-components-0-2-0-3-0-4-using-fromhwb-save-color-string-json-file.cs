// Generate a Color from HWB components (0.2,0.3,0.4) using FromHwb and save its color string in a JSON file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Create a color from HWB components (0.2, 0.3, 0.4)
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromHwb(0.2f, 0.3f, 0.4f);
            string colorString = color.ToRgbString();

            // Prepare JSON content
            var jsonObject = new { color = colorString };
            string json = JsonSerializer.Serialize(jsonObject);

            // Save JSON to file
            string outputPath = "color.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"Color string saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}