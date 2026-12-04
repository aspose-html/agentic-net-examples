// Convert an SVG file to JPG with ImageSaveOptions.PageSetup size set to custom dimensions 800x600 and save.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue""/>
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange""/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Output JPEG path
            string outputPath = "output.jpg";

            // Configure image save options with custom page size 800x600
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);
            Size size = new Size(800, 600);
            Margin margin = new Margin(0);
            Page page = new Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to JPEG
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine($"SVG has been converted to JPEG and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}