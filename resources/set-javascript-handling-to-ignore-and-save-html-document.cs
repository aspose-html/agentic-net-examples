// Set JavaScript handling to Ignore in ResourceHandlingOptions and save the HTML document with FileSystemResourceHandler.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><script>console.log('test');</script></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Create HTML document from inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Configure save options to ignore JavaScript resources
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.JavaScript = ResourceHandling.Ignore;

            // Define output folder for resources
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);

            // Use FileSystemResourceHandler to save resources to the folder
            FileSystemResourceHandler handler = new FileSystemResourceHandler(outputFolder);
            document.Save(handler, options);

            Console.WriteLine("HTML document saved successfully to folder: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}