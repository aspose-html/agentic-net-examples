// Load HTML, set CssOptions.MediaType to MediaType.Screen, render DOCX with embedded fonts, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "output.docx";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure DOCX save options
            DocSaveOptions saveOptions = new DocSaveOptions();
            // Embed all fonts
            saveOptions.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            // Set CSS media type to screen
            saveOptions.Css.MediaType = Aspose.Html.Rendering.MediaType.Screen;

            // Create a DOCX rendering device
            DocDevice device = new DocDevice(saveOptions, outputPath);

            // Render the document to DOCX
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}