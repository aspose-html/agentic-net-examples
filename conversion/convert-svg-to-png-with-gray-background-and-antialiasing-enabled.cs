// Convert an SVG file to PNG with gray background and antialiasing enabled.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string svgPath = "sample.svg";
            // Output PNG file path
            string pngPath = "output.png";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><circle cx=""100"" cy=""100"" r=""80"" fill=""red""/></svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Configure image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.BackgroundColor = Color.Gray;
            options.UseAntialiasing = true;

            // Convert SVG to PNG
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pngPath);

            Console.WriteLine($"SVG has been successfully converted to PNG: {pngPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}