// Convert an SVG file to PNG with teal background and antialiasing disabled.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string svgPath = "sample.svg";
            string pngPath = "result.png";

            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><circle cx='100' cy='100' r='80' fill='red' /></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.BackgroundColor = System.Drawing.Color.Teal;
            options.UseAntialiasing = false;

            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pngPath);

            Console.WriteLine($"SVG converted to PNG successfully: {pngPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}