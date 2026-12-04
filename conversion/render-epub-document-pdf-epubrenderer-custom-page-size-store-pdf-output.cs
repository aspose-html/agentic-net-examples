// Render an EPUB document to PDF using EpubRenderer, set a custom page size, and store the PDF output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = Path.Combine("Data", "sample.epub");
            string outputPath = Path.Combine("Output", "output.pdf");

            Directory.CreateDirectory(Path.GetDirectoryName(inputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            using (FileStream stream = File.OpenRead(inputPath))
            {
                Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

                Aspose.Html.Drawing.Page anyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
                options.PageSetup.AnyPage = anyPage;

                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);
                Aspose.Html.Rendering.EpubRenderer renderer = new Aspose.Html.Rendering.EpubRenderer();

                renderer.Render(device, stream);
            }

            Console.WriteLine("EPUB has been successfully rendered to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}