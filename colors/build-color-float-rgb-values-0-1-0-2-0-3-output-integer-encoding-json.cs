// Build a Color from float RGB values (0.1,0.2,0.3) and output its integer encoding to a JSON file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Build a color from float RGB values (0.1, 0.2, 0.3)
            var aspColor = Aspose.Html.Drawing.Color.FromRgb(0.1f, 0.2f, 0.3f);

            // Convert to integer ARGB encoding (alpha = 255)
            int a = 255;
            int r = (int)(aspColor.Red * 255);
            int g = (int)(aspColor.Green * 255);
            int b = (int)(aspColor.Blue * 255);
            int argb = (a << 24) | (r << 16) | (g << 8) | b;

            var result = new { Argb = argb };
            string json = System.Text.Json.JsonSerializer.Serialize(
                result,
                new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            System.IO.File.WriteAllText("color.json", json);
            System.Console.WriteLine("Color integer encoding saved to color.json");
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}