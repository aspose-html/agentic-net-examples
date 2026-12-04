// Set HTMLSaveOptions.ResourceHandlingOptions.MaxHandlingDepth to 3 and save the HTML document to a folder using FileSystemResourceHandler.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Configure save options with MaxHandlingDepth = 3
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 3;

            // Define output folder and ensure it exists
            string outputFolder = "output_resources";
            Directory.CreateDirectory(outputFolder);

            // Create a FileSystemResourceHandler to save resources to the folder
            Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler resourceHandler =
                new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(outputFolder);

            // Save the document using the resource handler and options
            document.Save(resourceHandler, options);

            Console.WriteLine("HTML document saved successfully to folder: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}