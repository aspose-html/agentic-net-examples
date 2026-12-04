// Convert an SVG file to JPG with ImageSaveOptions.PageSetup set to custom size 400x600 points and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input SVG and output JPG paths
            string inputSvgPath = "sample.svg";
            string outputJpgPath = "output.jpg";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(inputSvgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue"" />
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange"" />
</svg>";
                File.WriteAllText(inputSvgPath, svgContent);
            }

            // Configure image save options for JPEG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Set custom page size 400x600 points
            var size = new Aspose.Html.Drawing.Size(400, 600);
            var margin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertSVG(inputSvgPath, options, outputJpgPath);

            Console.WriteLine($"SVG has been converted to JPEG and saved to '{outputJpgPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}