// Convert HTML to PDF after inserting PDF bookmarks and save as bookmarks.pdf.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input HTML file and output PDF file paths
            string inputPath = "sample.html";
            string outputPath = "bookmarks.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1><p>This is a sample HTML document.</p></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // NOTE: Aspose.HTML does not provide a direct API for inserting PDF bookmarks.
            // If bookmark support is required, it would need to be handled via a different library
            // or by post-processing the generated PDF.

            // Convert HTML to PDF and save the result
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}