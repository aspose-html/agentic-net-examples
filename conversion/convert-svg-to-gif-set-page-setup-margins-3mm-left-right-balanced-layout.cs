// Convert SVG to GIF while setting ImageSaveOptions.PageSetup margins to 3 mm left and right for balanced layout.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG content
            string svgPath = "sample.svg";
            string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue""/>
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange""/>
</svg>";
            File.WriteAllText(svgPath, svgContent);

            // Set up image save options for GIF with custom margins
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);

            // Define page size (width and height in pixels)
            var pageSize = new Aspose.Html.Drawing.Size(0, 0); // size will be derived from SVG

            // Create margins: 3 mm left and right, 0 mm top and bottom
            var leftMargin = Aspose.Html.Drawing.Unit.FromMillimeters(3);
            var topMargin = Aspose.Html.Drawing.Unit.FromMillimeters(0);
            var rightMargin = Aspose.Html.Drawing.Unit.FromMillimeters(3);
            var bottomMargin = Aspose.Html.Drawing.Unit.FromMillimeters(0);
            var margin = new Aspose.Html.Drawing.Margin(leftMargin, topMargin, rightMargin, bottomMargin);

            // Assign page with margins to the options
            var page = new Aspose.Html.Drawing.Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to GIF
            string outputPath = "output.gif";
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

            Console.WriteLine("SVG has been successfully converted to GIF with custom margins.");
            Console.WriteLine($"Output file: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}