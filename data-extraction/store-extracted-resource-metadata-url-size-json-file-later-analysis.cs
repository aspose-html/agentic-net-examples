// Store extracted resource metadata such as URL and size in a JSON file for later analysis.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : FileSystemResourceHandler
{
    public List<Resource> Resources = new List<Resource>();

    public MyResourceHandler(string directory) : base(directory) { }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        Resources.Add(resource);
        base.HandleResource(resource, context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML content
            string inputHtml = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Hello World</h1>
    <img src=""https://example.com/logo.png"" alt=""Example Image"" />
</body>
</html>";
            File.WriteAllText(inputHtml, htmlContent);

            // Output paths
            string outputHtml = "output.html";
            string resourceDirectory = "resources";
            string jsonPath = "resources.json";

            // Ensure resource directory exists
            Directory.CreateDirectory(resourceDirectory);

            // Load document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtml);

            // Set up custom resource handler
            MyResourceHandler resourceHandler = new MyResourceHandler(resourceDirectory);
            HTMLSaveOptions options = new HTMLSaveOptions();

            // Save document and capture resources
            document.Save(resourceHandler, options);
            document.Save(outputHtml);

            // Prepare metadata list
            var metadataList = new List<object>();
            foreach (Resource resource in resourceHandler.Resources)
            {
                string url = resource.OriginalUrl != null ? resource.OriginalUrl.Href : string.Empty;
                string localPath = resource.OutputUrl != null ? resource.OutputUrl.Href : string.Empty;
                long size = 0;
                if (!string.IsNullOrEmpty(localPath) && File.Exists(localPath))
                {
                    size = new FileInfo(localPath).Length;
                }

                metadataList.Add(new
                {
                    Url = url,
                    LocalPath = localPath,
                    Size = size
                });
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(metadataList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);

            Console.WriteLine("Resource metadata saved to " + jsonPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}