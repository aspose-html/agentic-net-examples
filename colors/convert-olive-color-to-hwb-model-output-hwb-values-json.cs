// Convert an olive Color to HWB model using Convert(ColorModel.Hwb) and output HWB values in a JSON file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Create the olive color using CSS name
            Aspose.Html.Drawing.Color oliveColor = Aspose.Html.Drawing.Color.FromString("olive");

            // Convert to HWB color model
            Aspose.Html.Drawing.IColorComponents hwbComponents = oliveColor.Convert(Aspose.Html.Drawing.ColorModel.Hwb);

            // Extract HWB values
            float[] comps = hwbComponents.Components;
            float hue = comps.Length > 0 ? comps[0] : 0f;
            float whiteness = comps.Length > 1 ? comps[1] : 0f;
            float blackness = comps.Length > 2 ? comps[2] : 0f;
            float alpha = hwbComponents.Alpha;

            // Prepare JSON object
            var jsonObject = new
            {
                Hue = hue,
                Whiteness = whiteness,
                Blackness = blackness,
                Alpha = alpha
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

            // Output file path
            string outputPath = "olive_hwb.json";

            // Write JSON to file
            File.WriteAllText(outputPath, json);

            Console.WriteLine($"HWB values saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}