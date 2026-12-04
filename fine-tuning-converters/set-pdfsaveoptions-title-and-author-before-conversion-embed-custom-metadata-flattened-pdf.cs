// Set PdfSaveOptions.Title and Author before conversion to embed custom metadata into the flattened PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><form><input type='text' name='name' value=''></form></body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure PDF save options with flattened form fields and custom metadata
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;
            options.DocumentInfo.Title = "Custom Title";
            options.DocumentInfo.Author = "John Doe";

            // Output PDF file path
            string outputPath = "output.pdf";

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during PDF conversion: {ex.Message}");
        }
    }
}