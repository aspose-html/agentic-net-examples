// Validate that the output PDF file exists and its size exceeds a minimum threshold after conversion.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string htmlPath = "sample.html";
            string pdfPath = "output.pdf";

            // Create a minimal HTML file
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Set PDF save options
            PdfSaveOptions options = new PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, pdfPath);

            // Verify the output PDF file
            if (!File.Exists(pdfPath))
            {
                throw new Exception("PDF file was not created.");
            }

            FileInfo info = new FileInfo(pdfPath);
            if (info.Length == 0)
            {
                throw new Exception("PDF file is empty.");
            }

            Console.WriteLine("PDF conversion verification passed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}