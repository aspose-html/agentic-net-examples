// Convert an SVG file to DOCX with A5 size and 0.75-inch margins, save as a5_margins.docx.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string documentPath = "sample.svg";
            string savePath = "a5_margins.docx";

            // Create a minimal SVG file if it does not exist
            if (!File.Exists(documentPath))
            {
                string svgContent = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""200"" height=""200""><rect width=""200"" height=""200"" fill=""lightblue""/></svg>";
                File.WriteAllText(documentPath, svgContent);
            }

            // Load the SVG document
            SVGDocument document = new SVGDocument(documentPath);

            // Prepare DOCX save options
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Define A5 page size (approx. 420 x 595 points) and 0.75-inch margins (54 points)
            Size pageSize = new Size(420, 595);
            Margin pageMargin = new Margin(54, 54, 54, 54);
            Page page = new Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert SVG to DOCX
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, savePath);

            Console.WriteLine($"SVG has been successfully converted to DOCX: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}