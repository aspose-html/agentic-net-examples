// Log a summary of all extracted resources, including type and file path, after extraction.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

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

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string logPath = "resource_log.txt";
            string inputHtml = "sample.html";
            string resourceDirectory = "extracted_resources";

            // Ensure sample HTML exists
            if (!File.Exists(inputHtml))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src=\"https://example.com/image.png\" /><script src=\"https://example.com/script.js\"></script></body></html>";
                File.WriteAllText(inputHtml, sampleContent);
            }

            // Create output directory
            Directory.CreateDirectory(resourceDirectory);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtml);

            // Set up custom resource handler
            MyResourceHandler resourceHandler = new MyResourceHandler(resourceDirectory);

            // Save document with resources extracted
            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(resourceHandler, saveOptions);

            // Log summary of extracted resources
            foreach (Aspose.Html.Saving.Resource resource in resourceHandler.Resources)
            {
                string type = resource.MimeType != null ? resource.MimeType.Type : "unknown";
                string url = resource.OriginalUrl != null ? resource.OriginalUrl.Href : string.Empty;
                string localPath = resource.OutputUrl != null ? resource.OutputUrl.Href : string.Empty;
                string logLine = $"{type},{url},{localPath}";
                File.AppendAllText(logPath, logLine + Environment.NewLine);
            }

            Console.WriteLine("Resource extraction completed. Summary written to " + logPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}