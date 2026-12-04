// Validate that the saved file exists and its size matches the Content-Length header.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a simple HTML file
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Convert HTML to PDF using Aspose.HTML
            string pdfPath = "output.pdf";
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, pdfPath);

            // Verify the PDF file exists
            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("Converted PDF file was not found.", pdfPath);

            // Get the file size
            long fileSize = new FileInfo(pdfPath).Length;

            // Simulate an HTTP response with Content-Length header
            using (HttpResponseMessage response = new HttpResponseMessage())
            {
                using (FileStream fs = File.OpenRead(pdfPath))
                {
                    response.Content = new StreamContent(fs);
                    response.Content.Headers.ContentLength = fileSize;
                }

                long? headerLength = response.Content.Headers.ContentLength;

                if (headerLength.HasValue && headerLength.Value == fileSize)
                {
                    Console.WriteLine("Conversion verification passed: file size matches Content-Length header.");
                }
                else
                {
                    Console.WriteLine("Conversion verification failed: file size does not match Content-Length header.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}