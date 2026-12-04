// Render HTML to DOCX with DocRenderingOptions specifying portrait orientation and 1‑inch page margins.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<html><body><h1>Hello, DOCX!</h1><p>This is a sample document.</p></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Create rendering options for DOCX
            var options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();

            // Define page size (portrait) - 8 inches width, 11 inches height
            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8),
                Aspose.Html.Drawing.Length.FromInches(11));

            // Define 1‑inch margins on all sides
            var margin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(1),
                Aspose.Html.Drawing.Length.FromInches(1),
                Aspose.Html.Drawing.Length.FromInches(1),
                Aspose.Html.Drawing.Length.FromInches(1));

            // Create page with size and margin
            var page = new Aspose.Html.Drawing.Page(pageSize, margin);

            // Apply page setup
            options.PageSetup.AnyPage = page;

            // Embed fonts fully
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;

            // Output DOCX file path
            string outputPath = "output.docx";

            // Create DOC device
            var device = new Aspose.Html.Rendering.Doc.DocDevice(options, outputPath);

            // Render HTML to DOCX
            document.RenderTo(device);

            Console.WriteLine("HTML successfully rendered to DOCX: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}