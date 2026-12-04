// Load HTML file, enable PageSetup.AdjustToWidestPage, render DOCX with embedded fonts, and store.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.docx";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var renderOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            renderOptions.PageSetup.AdjustToWidestPage = true;
            renderOptions.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            var device = new Aspose.Html.Rendering.Doc.DocDevice(renderOptions, outputPath);
            document.RenderTo(device);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}