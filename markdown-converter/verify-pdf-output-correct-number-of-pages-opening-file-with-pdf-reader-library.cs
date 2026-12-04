// Verify PDF output contains the correct number of pages by opening the file with a PDF reader library.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string htmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            string pdfPath = Path.Combine(Path.GetTempPath(), "output.pdf");

            // Create a simple HTML file
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Page 1</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load HTML content (inline) with a base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);

            // Verify PDF file exists and is not empty
            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("PDF file was not created.", pdfPath);

            var fileInfo = new FileInfo(pdfPath);
            if (fileInfo.Length == 0)
                throw new InvalidDataException("PDF file is empty.");

            // NOTE: Verifying the exact number of pages would require a PDF reader library,
            // which is not available per the core policies. We verify existence and size instead.

            Console.WriteLine("PDF conversion succeeded. File size: {0} bytes.", fileInfo.Length);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}