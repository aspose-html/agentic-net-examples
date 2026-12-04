// Create a Color from Oklab components (0.6,0.1,0.2) using FromOklab and store its integer encoding in a JSON file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            var color = Aspose.Html.Drawing.Color.FromOklab(0.6f, 0.1f, 0.2f);
            uint intValue = color.ToUint();
            var data = new { color = intValue };
            string json = JsonSerializer.Serialize(data);
            string outputPath = "color.json";
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Color integer saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}