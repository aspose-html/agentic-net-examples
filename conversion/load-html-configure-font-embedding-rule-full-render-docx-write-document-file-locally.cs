// Load HTML, configure DocRenderingOptions.FontEmbeddingRule Full, render DOCX, and write document file locally.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a minimal HTML file
            string inputPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
            File.WriteAllText(inputPath, htmlContent);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure rendering options with full font embedding
            Aspose.Html.Rendering.Doc.DocRenderingOptions docOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            docOptions.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Set up the DOCX device
            string outputPath = "output.docx";
            Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(docOptions, outputPath);

            // Render the document to DOCX
            document.RenderTo(device);

            Console.WriteLine("Document rendered successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}