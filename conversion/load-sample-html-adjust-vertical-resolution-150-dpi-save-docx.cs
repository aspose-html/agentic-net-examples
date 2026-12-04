// Load sample.html, adjust DocSaveOptions.VerticalResolution to 150 DPI, then save DOCX as doc_vert_150.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "doc_vert_150.docx";

            // Create a minimal sample.html if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.VerticalResolution = 150;
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}