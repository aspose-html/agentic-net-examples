// Load sample.html, adjust DocSaveOptions.HorizontalResolution to 150 DPI, then save DOCX as doc_horiz_150.docx.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure the input HTML file exists
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Configure DOCX save options with 150 DPI horizontal resolution
            DocSaveOptions options = new DocSaveOptions();
            options.HorizontalResolution = 150;
            options.DocumentFormat = DocumentFormat.DOCX;

            // Convert and save as DOCX
            string outputPath = "doc_horiz_150.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}