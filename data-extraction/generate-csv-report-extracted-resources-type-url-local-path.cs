// Generate a CSV report listing each extracted resource with its type, URL, and local path.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

public class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler
{
    public System.Collections.Generic.List<Aspose.Html.Saving.Resource> Resources = new System.Collections.Generic.List<Aspose.Html.Saving.Resource>();

    public MyResourceHandler(string directory) : base(directory) { }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        Resources.Add(resource);
        base.HandleResource(resource, context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Define paths
            string inputHtml = "input.html";
            string outputHtml = "output.html";
            string resourceDirectory = "resources";
            string csvPath = "resources_report.csv";

            // Ensure sample input exists
            if (!System.IO.File.Exists(inputHtml))
            {
                System.IO.File.WriteAllText(inputHtml, "<html><head></head><body><img src=\"https://example.com/image.png\" /></body></html>");
            }

            // Ensure resource directory exists
            System.IO.Directory.CreateDirectory(resourceDirectory);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputHtml);

            // Create custom resource handler
            MyResourceHandler resourceHandler = new MyResourceHandler(resourceDirectory);

            // Save document with resources extracted
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(resourceHandler, options);

            // Generate CSV report
            using (System.IO.StreamWriter csvWriter = new System.IO.StreamWriter(csvPath, false))
            {
                csvWriter.WriteLine("Type,URL,LocalPath");
                foreach (Aspose.Html.Saving.Resource resource in resourceHandler.Resources)
                {
                    string type = resource.MimeType != null ? resource.MimeType.ToString() : "unknown";
                    string url = resource.OriginalUrl != null ? resource.OriginalUrl.ToString() : string.Empty;
                    string localPath = resource.OutputUrl != null ? resource.OutputUrl.ToString() : string.Empty;
                    csvWriter.WriteLine($"{type},{url},{localPath}");
                }
            }

            // Save the final HTML
            document.Save(outputHtml);

            System.Console.WriteLine("Processing completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}