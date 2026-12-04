// Convert an HTML string to DOCX using the one-line Converter.ConvertHTML overload and save to a path.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // HTML content to convert
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1><p>This is a sample document.</p></body></html>";
            // Base URI for the HTML content (no external resources)
            string baseUri = "about:blank";

            // Configure DOCX save options
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            saveOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            // Output file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.docx");

            // Perform conversion in a single call
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, saveOptions, outputPath);

            System.Console.WriteLine("HTML successfully converted to DOCX at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Conversion failed: " + ex.Message);
        }
    }
}