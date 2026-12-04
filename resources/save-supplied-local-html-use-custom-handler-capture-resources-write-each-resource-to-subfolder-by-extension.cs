// While saving supplied local HTML, use custom MemoryResourceHandler to capture resources, then write each resource to a subfolder based on its file extension.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving;
using Aspose.Html;

class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly List<(string Url, MemoryStream Stream)> _resources = new List<(string, MemoryStream)>();

    public IReadOnlyList<(string Url, MemoryStream Stream)> Resources => _resources;

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var memory = new MemoryStream();
        resource.Save(memory, context);
        memory.Position = 0;
        _resources.Add((resource.OriginalUrl.Href, memory));
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><img src=\"image.png\" alt=\"Sample Image\"/></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, "about:blank"))
            {
                // Capture resources with custom handler
                var handler = new MemoryResourceHandler();
                document.Save(handler); // Capture resources
                // Save the main HTML file
                string htmlOutputPath = Path.Combine(outputDir, "index.html");
                document.Save(htmlOutputPath);

                // Write captured resources to subfolders based on file extension
                foreach (var res in handler.Resources)
                {
                    // Determine file extension from original URL
                    var url = new Aspose.Html.Url(res.Url);
                    string pathname = url.Pathname ?? string.Empty;
                    string extension = Path.GetExtension(pathname);
                    if (string.IsNullOrEmpty(extension))
                    {
                        extension = ".bin";
                    }

                    // Create subfolder for this extension (without dot)
                    string subFolder = Path.Combine(outputDir, extension.TrimStart('.'));
                    Directory.CreateDirectory(subFolder);

                    // Determine file name
                    string fileName = Path.GetFileName(pathname);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = Guid.NewGuid().ToString() + extension;
                    }

                    // Write the resource to file
                    string resourcePath = Path.Combine(subFolder, fileName);
                    using (FileStream fs = File.Create(resourcePath))
                    {
                        res.Stream.CopyTo(fs);
                    }
                }
            }

            Console.WriteLine("Conversion and resource extraction completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}