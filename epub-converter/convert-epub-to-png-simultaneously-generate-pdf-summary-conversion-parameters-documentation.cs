// Convert EPUB to PNG and simultaneously generate a PDF summary of conversion parameters for documentation purposes.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(dataDir);
            Directory.CreateDirectory(outputDir);

            // Input EPUB file (ensure this file exists)
            string epubPath = Path.Combine(dataDir, "sample.epub");
            // Output PNG file
            string pngPath = Path.Combine(outputDir, "output.png");
            // Output PDF summary file
            string pdfPath = Path.Combine(outputDir, "summary.pdf");

            // Convert EPUB to PNG
            using (FileStream epubStream = File.OpenRead(epubPath))
            {
                ImageSaveOptions imgOptions = new ImageSaveOptions();
                imgOptions.HorizontalResolution = 300;
                imgOptions.VerticalResolution = 300;
                Aspose.Html.Converters.Converter.ConvertEPUB(epubStream, imgOptions, pngPath);
            }

            // Prepare HTML summary of conversion parameters
            string htmlContent = $@"
                <html>
                <head><title>EPUB Conversion Summary</title></head>
                <body>
                    <h1>Conversion Parameters</h1>
                    <ul>
                        <li>Input EPUB: {epubPath}</li>
                        <li>PNG Output: {pngPath}</li>
                        <li>Horizontal Resolution: 300 DPI</li>
                        <li>Vertical Resolution: 300 DPI</li>
                        <li>PDF Summary Output: {pdfPath}</li>
                    </ul>
                </body>
                </html>";
            // Create HTML document from string
            Aspose.Html.HTMLDocument htmlDoc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert HTML summary to PDF
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, pdfOptions, pdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}