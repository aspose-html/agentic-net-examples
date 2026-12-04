// Load SVG content from a string variable and convert to TIFF with a custom PageSetup size A4 and margins set to 1 cm.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // SVG content as a string
            string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'><rect width='200' height='200' fill='red'/></svg>";

            // Load SVG from string
            var document = new Aspose.Html.Dom.Svg.SVGDocument(svgContent);

            // Prepare image save options for TIFF
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);

            // Define A4 page size (approx. 2480x3508 pixels at 300 DPI) and 1 cm margins (≈38 pixels)
            var size = new Aspose.Html.Drawing.Size(2480, 3508);
            var margin = new Aspose.Html.Drawing.Margin(38, 38, 38, 38);
            var page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Output file path
            string outputPath = "output.tiff";

            // Convert SVG to TIFF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine($"SVG has been converted to TIFF and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}