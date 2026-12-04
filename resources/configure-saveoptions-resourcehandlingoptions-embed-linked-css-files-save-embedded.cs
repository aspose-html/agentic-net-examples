// Configure SaveOptions.ResourceHandlingOptions to embed linked CSS files, then save as embedded.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML and CSS files
            string htmlPath = "sample.html";
            string cssPath = "style.css";
            File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");
            string htmlContent = $"<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"{cssPath}\"></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure save options to embed linked CSS files
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.Default = Aspose.Html.Saving.ResourceHandling.Embed;

            // Save the document with embedded resources
            string outputPath = "embedded.html";
            document.Save(outputPath, options);

            Console.WriteLine($"Document saved with embedded CSS to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}