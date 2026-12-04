// Convert an SVG file to DOCX with page setup Letter and Css.MediaType set to Print.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string svgPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.svg");
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""100"" height=""100"" xmlns=""http://www.w3.org/2000/svg"">
  <circle cx=""50"" cy=""50"" r=""40"" stroke=""green"" stroke-width=""4"" fill=""yellow"" />
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Prepare output DOCX file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.docx");

            // Load SVG document
            SVGDocument document = new SVGDocument(svgPath);

            // Configure DOCX save options
            DocSaveOptions options = new DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Set page size to Letter (8.5in x 11in => 612pt x 792pt)
            Size pageSize = new Size(612, 792);
            Margin pageMargin = new Margin(0, 0, 0, 0);
            Page page = new Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX at:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}