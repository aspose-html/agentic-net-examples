// Render an MHTML document to PDF using MhtmlRenderer, apply a custom page size, and store the PDF file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.mhtml";
            string outputPath = "output.pdf";

            // Open MHTML file for reading
            System.IO.FileStream stream = System.IO.File.OpenRead(inputPath);

            // Create MHTML renderer
            Aspose.Html.Rendering.MhtmlRenderer renderer = new Aspose.Html.Rendering.MhtmlRenderer();

            // Configure PDF rendering options with a custom page size
            Aspose.Html.Rendering.Pdf.PdfRenderingOptions options = new Aspose.Html.Rendering.Pdf.PdfRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(600, 800));
            options.BackgroundColor = System.Drawing.Color.White;

            // Create PDF device
            Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(options, outputPath);

            // Render MHTML to PDF
            renderer.Render(device, stream);

            // Clean up
            device.Dispose();
            renderer.Dispose();
            stream.Dispose();

            Console.WriteLine("MHTML successfully rendered to PDF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}