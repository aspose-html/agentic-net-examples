// While saving supplied local HTML, override HandleResourceReference to replace all backslashes in resource paths with forward slashes.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class CustomResourceHandler : ResourceHandler
{
    private readonly string _mainOutputPath;
    private readonly string _resourcesFolder;

    public CustomResourceHandler(string mainOutputPath, string resourcesFolder)
    {
        _mainOutputPath = mainOutputPath;
        _resourcesFolder = resourcesFolder;
        Directory.CreateDirectory(_resourcesFolder);
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Determine output location for the resource
        string outputFilePath;
        if (string.IsNullOrEmpty(resource.OriginalReference) && resource.OriginalUrl == null)
        {
            // Main HTML document
            outputFilePath = _mainOutputPath;
        }
        else
        {
            string fileName = Path.GetFileName(resource.OriginalUrl.Href);
            outputFilePath = Path.Combine(_resourcesFolder, fileName);
        }

        resource.OutputUrl = new Url(outputFilePath);
        using (var stream = File.OpenWrite(outputFilePath))
        {
            resource.Save(stream, context);
        }
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Replace backslashes with forward slashes in the reference
        return resource.OriginalReference?.Replace('\\', '/');
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input HTML file
            string sourcePath = "sample.html";
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""images\sample.png"" />
    <link rel=""stylesheet"" href=""styles\main.css"" />
</body>
</html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            // Define output locations
            string outputPath = "output.html";
            string resourcesFolder = "output_resources";

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(sourcePath);

            // Configure save options
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Save with custom resource handler
            var handler = new CustomResourceHandler(outputPath, resourcesFolder);
            document.Save(handler, options);

            Console.WriteLine("HTML saved successfully to: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}