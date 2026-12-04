// For supplied local HTML, create a CI-friendly JSON report with selected rules and save to a predefined path.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string inputHtml = "input.html";
            string outputHtml = "output.html";
            string resourceDirectory = "resources";
            string jsonPath = "report.json";

            // Ensure resource directory exists
            if (!Directory.Exists(resourceDirectory))
                Directory.CreateDirectory(resourceDirectory);

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtml))
            {
                File.WriteAllText(inputHtml, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><script src=\"script.js\"></script></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtml);

            // Custom resource handler to capture resources
            MyResourceHandler resourceHandler = new MyResourceHandler(resourceDirectory);

            // Save the document with resource handling
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(resourceHandler, options);

            // Optionally save the processed HTML
            document.Save(outputHtml);

            // Build JSON report
            var reportItems = new List<object>();
            foreach (Aspose.Html.Saving.Resource resource in resourceHandler.Resources)
            {
                string type = resource.MimeType != null ? resource.MimeType.Type + "/" + resource.MimeType.SubType : "unknown";
                string url = resource.OriginalUrl != null ? resource.OriginalUrl.Href : string.Empty;
                string localPath = resource.OutputUrl != null ? resource.OutputUrl.Href : string.Empty;

                reportItems.Add(new
                {
                    Type = type,
                    Url = url,
                    LocalPath = localPath
                });
            }

            string json = JsonSerializer.Serialize(reportItems, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(jsonPath, json);

            Console.WriteLine("Conversion and JSON report completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Custom resource handler class
class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler
{
    public List<Aspose.Html.Saving.Resource> Resources = new List<Aspose.Html.Saving.Resource>();

    public MyResourceHandler(string directory) : base(directory) { }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        Resources.Add(resource);
        base.HandleResource(resource, context);
    }
}