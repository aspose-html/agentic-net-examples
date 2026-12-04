// Combine three SVG documents into a single PDF while specifying a custom page size via PdfRenderingOptions.PageSetup.AnyPage.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG files (if they do not exist)
            string svgPath1 = "sample1.svg";
            string svgPath2 = "sample2.svg";
            string svgPath3 = "sample3.svg";

            if (!File.Exists(svgPath1))
            {
                File.WriteAllText(svgPath1,
                    @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                        <rect width='200' height='200' fill='red'/>
                      </svg>");
            }

            if (!File.Exists(svgPath2))
            {
                File.WriteAllText(svgPath2,
                    @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                        <circle cx='100' cy='100' r='100' fill='green'/>
                      </svg>");
            }

            if (!File.Exists(svgPath3))
            {
                File.WriteAllText(svgPath3,
                    @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                        <polygon points='0,200 200,200 100,0' fill='blue'/>
                      </svg>");
            }

            // Load SVG documents
            Aspose.Html.Dom.Svg.SVGDocument doc1 = new Aspose.Html.Dom.Svg.SVGDocument(svgPath1);
            Aspose.Html.Dom.Svg.SVGDocument doc2 = new Aspose.Html.Dom.Svg.SVGDocument(svgPath2);
            Aspose.Html.Dom.Svg.SVGDocument doc3 = new Aspose.Html.Dom.Svg.SVGDocument(svgPath3);

            // Set up PDF rendering options with custom page size (e.g., 600x800 points)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(600, 800));

            // Output PDF path
            string outputPath = "combined.pdf";

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Create SVG renderer
            Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

            // Render each SVG document to the same PDF (each will start on a new page)
            renderer.Render(device, doc1);
            renderer.Render(device, doc2);
            renderer.Render(device, doc3);

            // Clean up
            device.Dispose();

            Console.WriteLine($"Successfully combined SVGs into PDF: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}