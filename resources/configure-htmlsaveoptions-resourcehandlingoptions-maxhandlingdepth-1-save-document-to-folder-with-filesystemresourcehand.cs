// Configure HTMLSaveOptions.ResourceHandlingOptions.MaxHandlingDepth to 1, then save the document to a folder with FileSystemResourceHandler.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with an external image
            string htmlContent = "<html><body><img src='https://example.com/image.png'></body></html>";
            // Create HTMLDocument from content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Prepare output folder
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);

            // Create FileSystemResourceHandler to save resources into the folder
            FileSystemResourceHandler resourceHandler = new FileSystemResourceHandler(outputFolder);

            // Configure HTMLSaveOptions with MaxHandlingDepth = 1
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 1;

            // Save the document using the resource handler and options
            document.Save(resourceHandler, options);

            Console.WriteLine("Document saved successfully to the output folder.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}