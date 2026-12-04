// Convert a magenta Color to HSV model using Convert(ColorModel.Hsv) and record HSV values in a JSON file.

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
            // Create magenta color (RGB: 255,0,255)
            Aspose.Html.Drawing.Color magenta = Aspose.Html.Drawing.Color.FromRgb(1.0f, 0.0f, 1.0f);

            // Convert to HSV model
            Aspose.Html.Drawing.IColorComponents hsv = magenta.Convert(Aspose.Html.Drawing.ColorModel.Hsv);

            // Extract HSV components (Hue, Saturation, Value)
            float hue = hsv.Components[0];
            float saturation = hsv.Components[1];
            float value = hsv.Components[2];

            // Prepare result object
            var result = new
            {
                Hue = hue,
                Saturation = saturation,
                Value = value
            };

            // Serialize to JSON with indentation
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Define output path and write JSON file
            string outputPath = "magenta_hsv.json";
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"HSV values saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}