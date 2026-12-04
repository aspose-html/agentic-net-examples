// Merge several SVG files into one PDF and set PdfRenderingOptions.BackgroundColor to transparent.

using System;
using System.IO;
using System.Drawing;

namespace AsposeHtmlSvgToPdfMerge
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Input SVG files (hard‑coded paths)
                string[] svgPaths = { "sample1.svg", "sample2.svg" };

                // Create minimal SVG files if they do not exist
                foreach (string path in svgPaths)
                {
                    if (!File.Exists(path))
                    {
                        string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                        File.WriteAllText(path, svgContent);
                    }
                }

                // Output PDF file
                string pdfPath = "merged.pdf";

                // Configure PDF rendering options
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                options.BackgroundColor = System.Drawing.Color.Transparent;
                // Set a default page size (e.g., 600x800 points)
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(600, 800));

                // Create PDF device
                using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, pdfPath))
                {
                    // Create SVG renderer
                    Aspose.Html.Rendering.SvgRenderer renderer = new Aspose.Html.Rendering.SvgRenderer();

                    // Render each SVG into the same PDF device (each call adds a new page)
                    foreach (string svgPath in svgPaths)
                    {
                        Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath);
                        renderer.Render(device, document);
                    }
                }

                Console.WriteLine($"Merged PDF created successfully at: {pdfPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}