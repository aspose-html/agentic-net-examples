// Convert enriched.html to output.pdf with Converter.ConvertHTML using PdfSaveOptions to preserve hyperlinks.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "enriched.html";
            string outputPath = "output.pdf";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><a href=\"https://example.com\">Example Link</a></body></html>");
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}