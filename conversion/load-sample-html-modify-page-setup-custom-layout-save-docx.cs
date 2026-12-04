// Load sample.html, modify DocSaveOptions.PageSetup for custom layout, then save DOCX as doc_pagesetup.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string documentPath = "sample.html";
            string outputPath = "doc_pagesetup.docx";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Prepare DOCX save options with custom page setup
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Define page size (width, height) in pixels
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(800, 600);

            // Define page margins (left, top, right, bottom) in pixels
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(50, 50, 50, 50);

            // Create a page with the specified size and margin
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);

            // Apply the custom page setup
            options.PageSetup.AnyPage = page;

            // Convert HTML to DOCX with the custom page setup
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}