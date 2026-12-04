// Configure SaveOptions.ResourceHandlingOptions to embed linked scripts, then save as scriptsEmbedded.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample files
            string folder = Path.Combine(Directory.GetCurrentDirectory(), "Sample");
            Directory.CreateDirectory(folder);

            string scriptPath = Path.Combine(folder, "script.js");
            File.WriteAllText(scriptPath, "console.log('Hello from script');");

            string htmlPath = Path.Combine(folder, "index.html");
            File.WriteAllText(htmlPath,
                "<!DOCTYPE html>" +
                "<html>" +
                "<head>" +
                "<title>Test</title>" +
                "<script src=\"script.js\"></script>" +
                "</head>" +
                "<body><h1>Sample</h1></body>" +
                "</html>");

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure save options to embed linked scripts
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = ResourceHandling.Embed;

            // Save the document with embedded scripts
            string outputPath = Path.Combine(folder, "scriptsEmbedded.html");
            document.Save(outputPath, options);

            Console.WriteLine($"Document saved with embedded scripts to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}