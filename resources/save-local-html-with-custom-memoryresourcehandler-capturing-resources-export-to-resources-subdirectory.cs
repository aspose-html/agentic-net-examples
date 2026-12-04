// While saving supplied local HTML, use custom MemoryResourceHandler to capture resources, then export each resource to a separate file in a "resources" subdirectory.

using System;
using System.Collections.Generic;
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
            // Prepare output directories
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);
            string resourcesDir = Path.Combine(outputDir, "resources");
            Directory.CreateDirectory(resourcesDir);

            // Prepare sample input HTML file
            string inputHtmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1><img src=\"https://via.placeholder.com/150\" alt=\"sample\"/></body></html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputHtmlPath, "about:blank"))
            {
                // Create custom resource handler
                MemoryResourceHandler handler = new MemoryResourceHandler(resourcesDir);

                // Save the document while capturing resources
                document.Save(handler, HTMLSaveFormat.Original);

                // Also save the main HTML file to the output directory
                string outputHtmlPath = Path.Combine(outputDir, "result.html");
                document.Save(outputHtmlPath, HTMLSaveFormat.Original);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

// Custom resource handler that captures resources in memory and writes each to a file
class MemoryResourceHandler : ResourceHandler
{
    private readonly string _resourcesDirectory;
    public List<Resource> Resources = new List<Resource>();

    public MemoryResourceHandler(string resourcesDirectory)
    {
        _resourcesDirectory = resourcesDirectory;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Determine a safe file name for the resource
        string originalUrl = resource.OriginalUrl != null ? resource.OriginalUrl.Href : "resource";
        string fileName = Path.GetFileName(originalUrl);
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = Guid.NewGuid().ToString();
        }

        string outputPath = Path.Combine(_resourcesDirectory, fileName);

        // Set the output URL for the resource
        resource.OutputUrl = new Url(outputPath);

        // Save the resource to the file
        using (FileStream fs = File.Create(outputPath))
        {
            resource.Save(fs, context);
        }

        // Keep the resource reference for possible later use
        Resources.Add(resource);
    }
}