// While saving supplied local HTML, use a custom ResourceHandler that embeds small image resources as data URLs and saves larger ones as files.

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

public class ImageEmbeddingResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputHtmlPath;
    private readonly string _resourcesFolder;
    private const int SizeThreshold = 8 * 1024; // 8 KB

    public ImageEmbeddingResourceHandler(string outputHtmlPath, string resourcesFolder)
    {
        _outputHtmlPath = outputHtmlPath;
        _resourcesFolder = resourcesFolder;
        if (!System.IO.Directory.Exists(_resourcesFolder))
        {
            System.IO.Directory.CreateDirectory(_resourcesFolder);
        }
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Main HTML document (no original reference)
        if (string.IsNullOrEmpty(resource.OriginalReference))
        {
            resource.OutputUrl = new Aspose.Html.Url(new System.Uri(_outputHtmlPath).AbsoluteUri);
            using (var fs = new System.IO.FileStream(_outputHtmlPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
            {
                resource.Save(fs, context);
            }
            return;
        }

        // Process image resources
        if (resource.MimeType.Type == "image")
        {
            using (var ms = new System.IO.MemoryStream())
            {
                resource.Save(ms, context);
                var data = ms.ToArray();
                if (data.Length <= SizeThreshold)
                {
                    // Embed small images as data URLs
                    resource.Embed(context);
                }
                else
                {
                    // Save larger images as separate files
                    string fileName = System.IO.Path.GetFileName(resource.OriginalReference);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = System.Guid.NewGuid().ToString() + "." + resource.MimeType.SubType;
                    }
                    string filePath = System.IO.Path.Combine(_resourcesFolder, fileName);
                    resource.OutputUrl = new Aspose.Html.Url(new System.Uri(filePath).AbsoluteUri);
                    using (var fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
                    {
                        resource.Save(fs, context);
                    }
                }
            }
            return;
        }

        // Default handling for non‑image resources: save to resources folder
        string defaultFileName = System.IO.Path.GetFileName(resource.OriginalReference);
        if (string.IsNullOrEmpty(defaultFileName))
        {
            defaultFileName = System.Guid.NewGuid().ToString() + "." + resource.MimeType.SubType;
        }
        string defaultPath = System.IO.Path.Combine(_resourcesFolder, defaultFileName);
        resource.OutputUrl = new Aspose.Html.Url(new System.Uri(defaultPath).AbsoluteUri);
        using (var fs = new System.IO.FileStream(defaultPath, System.IO.FileMode.Create, System.IO.FileAccess.Write))
        {
            resource.Save(fs, context);
        }
    }
}

public class Program
{
    public static async System.Threading.Tasks.Task Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";
            string resourcesFolder = "output_resources";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><h1>Sample</h1>" +
                                    "<img src=\"https://via.placeholder.com/150\" />" +
                                    "<img src=\"https://via.placeholder.com/2000\" />" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var handler = new ImageEmbeddingResourceHandler(outputPath, resourcesFolder);
                // Save the document using the custom resource handler
                document.Save(handler);
            }

            System.Console.WriteLine("HTML saved to: " + outputPath);
            System.Console.WriteLine("Resources saved to folder: " + resourcesFolder);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}