// Ensure Unicode characters render correctly by setting appropriate encoding when loading HTML files for conversion.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.pdf";

            // Create a minimal HTML file with Unicode characters if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"></head><body><h1>Unicode Test – 測試</h1><p>Emoji: 😊</p></body></html>";
                File.WriteAllText(sourcePath, sampleHtml, Encoding.UTF8);
            }

            // Load HTML content with explicit UTF-8 encoding
            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding("utf-8"));

            // Create HTMLDocument from the content (inline HTML) with a base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set up PDF save options (default options are sufficient for this example)
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert the HTML document to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"Conversion completed successfully. PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}