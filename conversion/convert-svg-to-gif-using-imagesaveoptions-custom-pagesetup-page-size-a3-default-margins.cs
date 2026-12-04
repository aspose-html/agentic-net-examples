// Convert SVG to GIF using ImageSaveOptions with custom PageSetup page size A3 and default margins.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG file
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='orange' />
  <circle cx='100' cy='100' r='80' fill='green' />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Output GIF path
            string outputPath = "output.gif";

            // Configure image save options for GIF with A3 page size
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);

            // A3 size in pixels (approx. 1123 x 1587 at 96 DPI)
            Size pageSize = new Size(1123, 1587);
            Margin pageMargin = new Margin(); // default margins
            Page page = new Page(pageSize, pageMargin);

            options.PageSetup.AnyPage = page;

            // Convert SVG to GIF
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine($"SVG has been successfully converted to GIF: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}