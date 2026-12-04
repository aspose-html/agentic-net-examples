// Save HTML with resources to memory via custom MemoryResourceHandler, then package memory streams as files in a ZIP.

using System;
using System.IO;
using System.Collections.Generic;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving.ResourceHandlers;
using Aspise = Aspose.Html;

class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler, IDisposable
{
    private readonly List<(string Name, MemoryStream Stream)> _resources = new List<(string, MemoryStream)>();

    public IReadOnlyList<(string Name, MemoryStream Stream)> Resources => _resources;

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Determine a file name for the resource
        string name = resource.OriginalReference;
        if (string.IsNullOrEmpty(name))
        {
            name = "document.html";
        }
        else
        {
            // Remove any query or fragment parts
            int q = name.IndexOf('?');
            if (q >= 0) name = name.Substring(0, q);
            int f = name.IndexOf('#');
            if (f >= 0) name = name.Substring(0, f);
            // If the name contains path separators, keep only the file name
            name = Path.GetFileName(name);
        }

        // Ensure a unique name for duplicate resources
        string uniqueName = name;
        int counter = 1;
        while (_resources.Exists(r => r.Name.Equals(uniqueName, StringComparison.OrdinalIgnoreCase)))
        {
            uniqueName = $"{Path.GetFileNameWithoutExtension(name)}_{counter}{Path.GetExtension(name)}";
            counter++;
        }

        var ms = new MemoryStream();
        // Set a placeholder OutputUrl required by Save
        resource.OutputUrl = new Aspose.Html.Url($"memory://{Guid.NewGuid()}");
        resource.Save(ms, context);
        ms.Position = 0;
        _resources.Add((uniqueName, ms));
    }

    public override Task HandleResourceAsync(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context, CancellationToken cancellationToken)
    {
        // Synchronous handling is sufficient for this example
        HandleResource(resource, context);
        return Task.CompletedTask;
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Return the original reference unchanged
        return resource.OriginalReference;
    }

    public void Dispose()
    {
        foreach (var r in _resources)
        {
            r.Stream.Dispose();
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an external image resource
            string html = @"<html>
<head>
    <link rel='stylesheet' href='style.css' />
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <img src='image.png' alt='Sample Image' />
</body>
</html>";

            // Create minimal external resources
            string basePath = Path.Combine(Path.GetTempPath(), "AsposeHtmlSample");
            Directory.CreateDirectory(basePath);
            File.WriteAllText(Path.Combine(basePath, "style.css"), "body { background-color: #f0f0f0; }");
            // Create a tiny PNG image (1x1 pixel, white)
            byte[] pngBytes = new byte[]
            {
                0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,
                0x00,0x00,0x00,0x0D,0x49,0x48,0x44,0x52,
                0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,
                0x08,0x02,0x00,0x00,0x00,0x90,0x77,0x53,
                0xDE,0x00,0x00,0x00,0x0A,0x49,0x44,0x41,
                0x54,0x08,0xD7,0x63,0xF8,0xCF,0xC0,0x00,
                0x00,0x04,0x00,0x01,0xE2,0x26,0x05,0x9B,
                0x00,0x00,0x00,0x00,0x49,0x45,0x4E,0x44,
                0xAE,0x42,0x60,0x82
            };
            File.WriteAllBytes(Path.Combine(basePath, "image.png"), pngBytes);

            // Load HTML document with base URI pointing to the temporary folder
            string baseUri = new Uri(basePath + Path.DirectorySeparatorChar).AbsoluteUri;
            var document = new Aspose.Html.HTMLDocument(html, baseUri);

            // Use custom memory resource handler
            using var resourceHandler = new MemoryResourceHandler();
            document.Save(resourceHandler, Aspose.Html.Saving.HTMLSaveFormat.Original);

            // Package captured streams into a ZIP archive
            string zipPath = Path.Combine(basePath, "output.zip");
            using (var zipFile = new FileStream(zipPath, FileMode.Create))
            using (var archive = new ZipArchive(zipFile, ZipArchiveMode.Create))
            {
                foreach (var res in resourceHandler.Resources)
                {
                    var entry = archive.CreateEntry(res.Name, CompressionLevel.Optimal);
                    using (var entryStream = entry.Open())
                    {
                        res.Stream.CopyTo(entryStream);
                    }
                }
            }

            Console.WriteLine($"HTML and resources have been saved to memory and packaged into: {zipPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}