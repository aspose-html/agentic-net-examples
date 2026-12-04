// Using supplied local HTML, create a style element with -aspose- current page number function, append, render PDF.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p class=\"page-number\">Page </p><p>Hello, Aspose.HTML!</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a style element with -aspose- current page number function
            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.TextContent = ".page-number:before { content: counter(page); }";

            // Append the style element safely
            document.Body.AppendChild(style);

            // Render the document to PDF
            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                var renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document);
            }

            Console.WriteLine("PDF generated successfully at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}