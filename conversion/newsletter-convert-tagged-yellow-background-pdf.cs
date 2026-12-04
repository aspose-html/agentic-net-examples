// Combine BackgroundColor Yellow with IsTaggedPdf true, convert newsletter.html to TaggedYellow.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "newsletter.html";
            string outputPath = "TaggedYellow.pdf";

            // Ensure the input HTML file exists
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Newsletter</title></head><body><h1>Sample Newsletter</h1><p>This is a sample newsletter content.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure PDF save options
            PdfSaveOptions options = new PdfSaveOptions();
            options.IsTaggedPdf = true;
            options.BackgroundColor = System.Drawing.Color.Yellow;

            // Convert HTML to PDF with the specified options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}