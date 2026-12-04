// Capture HTML resources with custom MemoryResourceHandler, then generate a JSON manifest containing each resource URI, type, and size.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class MemoryResourceHandler : ResourceHandler
{
    public List<ResourceInfo> Resources { get; } = new List<ResourceInfo>();

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Assign a temporary output URL required by the API
        string tempPath = Path.GetTempFileName();
        resource.OutputUrl = new Url(tempPath);

        using (var ms = new MemoryStream())
        {
            resource.Save(ms, context);
            long size = ms.Length;

            Resources.Add(new ResourceInfo
            {
                Uri = resource.OriginalReference,
                Type = $"{resource.MimeType.Type}/{resource.MimeType.SubType}",
                Size = size
            });
        }
    }
}

class ResourceInfo
{
    public string Uri { get; set; }
    public string Type { get; set; }
    public long Size { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <link rel=""stylesheet"" href=""https://example.com/style.css"">
</head>
<body>
    <img src=""https://example.com/image.png"" alt=""Sample Image"">
    <script src=""https://example.com/script.js""></script>
</body>
</html>";
            string baseUrl = "https://example.com/";

            // Load HTML document from inline content
            HTMLDocument document = new HTMLDocument(html, baseUrl);

            // Capture resources
            var handler = new MemoryResourceHandler();
            document.Save(handler);

            // Serialize manifest to JSON
            string json = JsonSerializer.Serialize(handler.Resources, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}