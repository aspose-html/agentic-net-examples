// While saving supplied local HTML, create a subclass overriding HandleResource to filter out .svg files from being saved.

using System;
using System.IO;

class SvgFilteringResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler _innerHandler;

    public SvgFilteringResourceHandler(string outputFolder)
    {
        _innerHandler = new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(outputFolder);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Filter out SVG resources
        if (resource.MimeType.Type == "image" && resource.MimeType.SubType == "svg+xml")
        {
            // Do not save SVG resources
            return;
        }

        // Delegate handling of other resources to the default file system handler
        _innerHandler.HandleResource(resource, context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output folder
            string inputHtmlPath = "sample.html";
            string outputFolder = "output";

            // Ensure the output folder exists
            Directory.CreateDirectory(outputFolder);

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                File.WriteAllText(inputHtmlPath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello World</h1><img src=\"image.svg\" /></body></html>");
            }

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Save the document using the custom resource handler that filters out .svg files
            document.Save(new SvgFilteringResourceHandler(outputFolder));

            Console.WriteLine("HTML saved successfully. Resources other than SVG have been stored in the output folder.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}