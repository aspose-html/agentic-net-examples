// Parse the color string "#ff8800" with FromString and save its name and color string to a JSON file.

using System;
using System.IO;
using System.Text.Json;

class ColorInfo
{
    public string Name { get; set; }
    public string ColorString { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            // Parse the color string using Aspose.Html.Drawing.Color.FromString
            var color = Aspose.Html.Drawing.Color.FromString("#ff8800");
            // Get the color name (if any)
            string name = color.ToName();

            var info = new ColorInfo
            {
                Name = name,
                ColorString = "#ff8800"
            };

            string json = JsonSerializer.Serialize(info, new JsonSerializerOptions { WriteIndented = true });
            string outputPath = "colorInfo.json";

            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Color information saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}