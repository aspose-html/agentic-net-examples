// Convert SVG to GIF using ImageSaveOptions where PageSetup page size is set to A4 and margins are 0.5 cm.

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
            // Define input SVG and output GIF paths
            string svgPath = "sample.svg";
            string outputPath = "output.gif";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Configure image save options for GIF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);

            // Set page size to A4 (595 x 842 points) and margins to 0.5 cm
            Page page = new Page(
                new Size(595, 842),
                new Margin(Unit.FromCentimeters(0.5))
            );
            options.PageSetup.AnyPage = page;

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to GIF:");
            Console.WriteLine($"Input : {Path.GetFullPath(svgPath)}");
            Console.WriteLine($"Output: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}