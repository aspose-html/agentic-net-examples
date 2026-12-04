// While saving supplied local HTML, use custom MemoryResourceHandler to store linked resources, then iterate over captured streams, seek to beginning, and save as files.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Prepare sample HTML file
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><img src=\"https://example.com/image.png\" alt=\"Example Image\"/></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, "file:///" + Directory.GetCurrentDirectory() + "/");

            // Create custom resource handler to capture linked resources in memory
            MemoryResourceHandler resourceHandler = new MemoryResourceHandler();

            // Save document using the resource handler (resources will be captured)
            document.Save(resourceHandler);

            // Also save the main HTML file to the output directory
            string outputHtmlPath = Path.Combine(outputDir, "output.html");
            document.Save(outputHtmlPath);

            // Iterate over captured resource streams and write them to files
            for (int i = 0; i < resourceHandler.Streams.Count; i++)
            {
                System.IO.MemoryStream memory = resourceHandler.Streams[i];
                memory.Seek(0, SeekOrigin.Begin);
                string resourceFileName = $"resource_{i}";
                // Preserve original extension if possible
                string originalReference = resourceHandler.ResourceReferences[i];
                string extension = Path.GetExtension(originalReference);
                if (!string.IsNullOrEmpty(extension))
                {
                    resourceFileName += extension;
                }
                else
                {
                    resourceFileName += ".bin";
                }
                string resourcePath = Path.Combine(outputDir, resourceFileName);
                using (FileStream fs = File.Create(resourcePath))
                {
                    memory.CopyTo(fs);
                }
            }

            // Cleanup
            document.Dispose();
            resourceHandler.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}

// Custom resource handler that stores each resource in a MemoryStream
sealed class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler, IDisposable
{
    public List<MemoryStream> Streams { get; } = new List<MemoryStream>();
    public List<string> ResourceReferences { get; } = new List<string>();

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Create a memory stream for the resource content
        MemoryStream ms = new MemoryStream();
        // Set a dummy output URL (required by the API)
        resource.OutputUrl = new Aspose.Html.Url("memory:" + resource.OriginalReference);
        // Save the resource content into the memory stream
        resource.Save(ms, context);
        // Store the stream and reference for later use
        Streams.Add(ms);
        ResourceReferences.Add(resource.OriginalReference);
    }

    // Optional overrides (no custom behavior needed)
    public override System.Threading.Tasks.Task HandleResourceAsync(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context, System.Threading.CancellationToken cancellationToken)
    {
        // Use the synchronous implementation
        HandleResource(resource, context);
        return System.Threading.Tasks.Task.CompletedTask;
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Return the original reference unchanged
        return resource.OriginalReference;
    }

    public void Dispose()
    {
        foreach (var ms in Streams)
        {
            ms.Dispose();
        }
    }
}