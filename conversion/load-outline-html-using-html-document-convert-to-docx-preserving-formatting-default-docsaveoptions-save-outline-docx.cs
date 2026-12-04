// Load outline.html using HTMLDocument, convert to DOCX preserving formatting with default DocSaveOptions, and save outline.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "outline.html";
            string savePath = "outline.docx";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Outline</h1><p>This is a sample outline.</p></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Create default DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Convert HTML to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"Conversion completed successfully. Output saved to '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}