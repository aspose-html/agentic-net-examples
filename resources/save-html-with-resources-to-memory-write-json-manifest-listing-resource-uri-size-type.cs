// After saving HTML with resources to memory, write a JSON manifest listing each resource URI, size, and type.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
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
using Aspose.Html.Saving.ResourceHandlers;
using AspNetCore = Aspose.Html;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output");
            System.IO.Directory.CreateDirectory(outputDir);

            string htmlContent = "<html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><img src=\"image.png\"/></body></html>";
            string baseUrl = "https://example.com/";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUrl))
            {
                var resourceHandler = new MemoryResourceHandler();

                var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                // Optional: limit resource handling depth
                saveOptions.ResourceHandlingOptions.MaxHandlingDepth = 10;

                document.Save(resourceHandler, saveOptions);

                var manifestItems = resourceHandler.Items.Select(item => new
                {
                    uri = item.Uri,
                    size = item.Size,
                    type = item.Type
                }).ToList();

                string json = System.Text.Json.JsonSerializer.Serialize(manifestItems, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                string manifestPath = System.IO.Path.Combine(outputDir, "manifest.json");
                System.IO.File.WriteAllText(manifestPath, json);
                System.Console.WriteLine($"JSON manifest written to: {manifestPath}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

sealed class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly List<ManifestItem> _items = new List<ManifestItem>();
    public IReadOnlyList<ManifestItem> Items => _items;

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        var ms = new System.IO.MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;

        var item = new ManifestItem
        {
            Uri = resource.OriginalUrl.Href,
            Size = ms.Length,
            Type = $"{resource.MimeType.Type}/{resource.MimeType.SubType}"
        };
        _items.Add(item);

        // Assign a dummy output URL to satisfy the save process
        resource.OutputUrl = new Aspose.Html.Url("about:blank");
    }
}

class ManifestItem
{
    public string Uri { get; set; }
    public long Size { get; set; }
    public string Type { get; set; }
}