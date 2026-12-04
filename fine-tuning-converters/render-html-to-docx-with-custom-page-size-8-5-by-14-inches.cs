// Render HTML to DOCX with custom page size of 8.5 by 14 inches using DocRenderingOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";

            // Load HTML document from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Configure rendering options with custom page size (8.5 x 14 inches)
            var options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5),
                    Aspose.Html.Drawing.Length.FromInches(14)));
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Output DOCX file path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.docx");

            // Create DOCX rendering device
            var device = new Aspose.Html.Rendering.Doc.DocDevice(options, outputPath);

            // Render HTML to DOCX
            document.RenderTo(device);

            Console.WriteLine("HTML successfully rendered to DOCX at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}