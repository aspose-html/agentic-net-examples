// Set ResourceHandlingOptions.JavaScript to Embed, then save HTML and its scripts to a folder using FileSystemResourceHandler.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an external script reference
            string htmlContent = "<!DOCTYPE html><html><head><script src=\"script.js\"></script></head><body><h1>Hello World</h1></body></html>";
            // Base URI for resolving relative resources (no actual files needed for this example)
            string baseUri = "about:blank";

            // Load HTML from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Configure save options to embed JavaScript resources
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;

            // Output folder where HTML and its resources will be saved
            string outputFolder = "SavedHtml";
            Directory.CreateDirectory(outputFolder);

            // Resource handler that writes resources to the specified folder
            Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler handler = new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(outputFolder);

            // Save the document using the handler and options
            document.Save(handler, options);

            Console.WriteLine("HTML saved with embedded scripts to folder: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}