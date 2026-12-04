// Load HTML, apply DocRenderingOptions.FontEmbeddingRule Full, render to DOCX, and save document locally.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.docx";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><body><p>Hello, World!</p></body></html>";
                System.IO.File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure rendering options with full font embedding
            Aspose.Html.Rendering.Doc.DocRenderingOptions docOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            docOptions.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Create a DOCX rendering device
            Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(docOptions, outputPath);

            // Render the document to DOCX
            document.RenderTo(device);

            Console.WriteLine("Document successfully rendered to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}