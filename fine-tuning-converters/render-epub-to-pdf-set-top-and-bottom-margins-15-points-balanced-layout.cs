// Render an EPUB to PDF and set both top and bottom margins to 15 points for balanced layout.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input EPUB file path (replace with an existing EPUB file)
            string inputPath = "sample.epub";
            // Output PDF file path
            string outputPath = "output.pdf";

            // Open the EPUB file as a stream
            using (FileStream epubStream = File.OpenRead(inputPath))
            {
                // Create the EPUB renderer
                var renderer = new Aspose.Html.Rendering.EpubRenderer();

                // Configure PDF rendering options with page size and margins (15 points top and bottom)
                var pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
                var page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(595, 842), // A4 size in points
                    new Aspose.Html.Drawing.Margin(0, 15, 0, 15) // left, top, right, bottom margins
                );
                pdfOptions.PageSetup.AnyPage = page;

                // Create PDF device with the specified options and output path
                var pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

                // Render the EPUB to PDF
                renderer.Render(pdfDevice, epubStream);
            }

            Console.WriteLine("EPUB has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion: " + ex.Message);
        }
    }
}