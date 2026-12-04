// Render an EPUB stream to PDF using EpubRenderer with default rendering options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input EPUB file and output PDF file paths
            string inputPath = "sample.epub";
            string outputPath = "output.pdf";

            // Open the EPUB file as a stream
            System.IO.Stream epubStream = System.IO.File.OpenRead(inputPath);

            // Create the EPUB renderer
            Aspose.Html.Rendering.EpubRenderer renderer = new Aspose.Html.Rendering.EpubRenderer();

            // Set up PDF rendering options (default options)
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions pdfOptions = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();

            // (Optional) Define a page size if needed; here we use default A4 size via options
            // Aspose.Html.Drawing.Page anyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(595, 842));
            // pdfOptions.PageSetup.AnyPage = anyPage;

            // Create a PDF device with the output path
            Aspose.Html.Rendering.Pdf.PdfDevice pdfDevice = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfOptions, outputPath);

            // Render the EPUB stream to PDF
            renderer.Render(pdfDevice, epubStream);

            // Close the stream
            epubStream.Close();

            Console.WriteLine("EPUB has been successfully rendered to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}