// Convert an SVG file to DOCX with page size B5 and margins 0.5 inches.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file path
            string documentPath = "input.svg";
            // Output DOCX file path
            string savePath = "output.docx";

            // Load SVG document
            Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(documentPath);

            // Prepare DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Define B5 page size (approx. 6.93in x 9.84in) in points (1in = 72pt)
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(499, 708);
            // Define margins of 0.5 inches (36pt) on all sides
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(36, 36, 36, 36);
            // Create page setup
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}