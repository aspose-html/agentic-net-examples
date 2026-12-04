// Load an SVG file and convert to TIFF with a custom PageSetup size A4 and margins set to 0.5 cm.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            System.String documentPath = "input.svg";
            // Output TIFF file path
            System.String savePath = "output.tiff";

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Create image save options for TIFF
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
            options.Compression = Aspose.Html.Rendering.Image.Compression.None;
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Define A4 page size (595 x 842 points) and 0.5 cm margins
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(595, 842);
            Aspose.Html.Drawing.Length marginLength = Aspose.Html.Drawing.Unit.FromCentimeters(0.5);
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(marginLength);
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to TIFF
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}