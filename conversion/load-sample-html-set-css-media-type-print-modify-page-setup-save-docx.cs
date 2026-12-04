// Load sample.html, set Css.MediaType to Print and modify PageSetup together, then save DOCX as doc_css_pagesetup.docx.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure sample HTML file exists
            string documentPath = "sample.html";
            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Prepare DOCX save options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Set CSS media type to Print
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

            // Define page size (8 x 11 inches) and margin (1 inch)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8),
                Aspose.Html.Drawing.Length.FromInches(11));

            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(1));

            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            // Apply page setup
            options.PageSetup.AnyPage = page;

            // Convert and save as DOCX
            string outputPath = "doc_css_pagesetup.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}