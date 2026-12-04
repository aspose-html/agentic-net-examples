// Render multiple SVG documents into a single PDF while applying PdfRenderingOptions.PageSetup.AnyPage for custom dimensions.

using System;
using System.IO;

namespace AsposeHtmlSvgToPdfExample
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Prepare input and output folders
                string inputFolder = "InputSvgs";
                string outputFolder = "Output";
                if (!Directory.Exists(inputFolder))
                    Directory.CreateDirectory(inputFolder);
                if (!Directory.Exists(outputFolder))
                    Directory.CreateDirectory(outputFolder);

                // Define SVG file paths
                string svgPath1 = Path.Combine(inputFolder, "sample1.svg");
                string svgPath2 = Path.Combine(inputFolder, "sample2.svg");

                // Create minimal SVG files if they do not exist
                if (!File.Exists(svgPath1))
                {
                    string svgContent1 = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                    File.WriteAllText(svgPath1, svgContent1);
                }
                if (!File.Exists(svgPath2))
                {
                    string svgContent2 = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><circle cx=\"100\" cy=\"100\" r=\"80\" fill=\"blue\"/></svg>";
                    File.WriteAllText(svgPath2, svgContent2);
                }

                // Load SVG documents
                Aspose.Html.Dom.Svg.SVGDocument document1 = new Aspose.Html.Dom.Svg.SVGDocument(svgPath1);
                Aspose.Html.Dom.Svg.SVGDocument document2 = new Aspose.Html.Dom.Svg.SVGDocument(svgPath2);

                // Create SVG renderer
                Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

                // Configure PDF rendering options with custom page size
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(600, 800));

                // Create PDF device
                string pdfPath = Path.Combine(outputFolder, "merged.pdf");
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath);

                // Render both SVG documents into a single PDF
                renderer.Render(device, document1, document2);

                Console.WriteLine("PDF created successfully at: " + pdfPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}