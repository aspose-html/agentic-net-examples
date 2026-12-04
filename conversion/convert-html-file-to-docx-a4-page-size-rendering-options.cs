// Convert an HTML file to DOCX with A4 page size via rendering options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file path and create a minimal sample if it does not exist
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Define output DOCX file path
            string outputPath = "output.docx";

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure rendering options for DOCX with A4 page size
            var renderOptions = new Aspose.Html.Rendering.Doc.DocRenderingOptions();
            renderOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.27),
                    Aspose.Html.Drawing.Length.FromInches(11.69)
                )
            );
            renderOptions.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Create a DOCX device with the rendering options
            var device = new Aspose.Html.Rendering.Doc.DocDevice(renderOptions, outputPath);

            // Render the HTML document to DOCX
            document.RenderTo(device);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}