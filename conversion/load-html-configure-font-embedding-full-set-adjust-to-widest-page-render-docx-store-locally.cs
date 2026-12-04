// Load HTML, configure DocRenderingOptions.FontEmbeddingRule Full, set PageSetup.AdjustToWidestPage, render DOCX, and store locally.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure rendering options
            var options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
            options.PageSetup.AdjustToWidestPage = true;

            // Render to DOCX
            string outputPath = "output.docx";
            var device = new Aspose.Html.Rendering.Doc.DocDevice(options, outputPath);
            document.RenderTo(device);

            Console.WriteLine("DOCX saved to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}