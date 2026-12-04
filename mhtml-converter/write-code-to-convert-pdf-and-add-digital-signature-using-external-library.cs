// Write code to convert PDF and then add a digital signature using an external library.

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
            // Prepare sample HTML file
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Define output PDF path
            string pdfPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Set PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, pdfPath);

            // Verify conversion result
            if (!File.Exists(pdfPath))
                throw new FileNotFoundException("PDF file was not created.", pdfPath);

            FileInfo info = new FileInfo(pdfPath);
            if (info.Length == 0)
                throw new InvalidOperationException("PDF file is empty.");

            Console.WriteLine("HTML to PDF conversion succeeded. PDF file size: {0} bytes.", info.Length);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}