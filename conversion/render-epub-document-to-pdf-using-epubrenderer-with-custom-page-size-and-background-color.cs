// Render an EPUB document to PDF via EpubRenderer, apply a custom page size and background color, and output PDF.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.pdf";

            using (Stream stream = File.OpenRead(inputPath))
            {
                var renderer = new Aspose.Html.Rendering.EpubRenderer();
                var options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

                // Set custom page size (width: 800px, height: 1000px)
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 1000));

                // Set background color
                options.BackgroundColor = Color.LightGray;

                var device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
                renderer.Render(device, stream);
            }

            Console.WriteLine("EPUB has been rendered to PDF successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}