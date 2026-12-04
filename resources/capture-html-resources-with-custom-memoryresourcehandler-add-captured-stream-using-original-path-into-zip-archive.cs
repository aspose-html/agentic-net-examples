// Capture HTML resources with custom MemoryResourceHandler, then add each captured stream using its original path into a ZIP archive.

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

class MemoryResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler, IDisposable
{
    public List<(string OriginalUrl, MemoryStream Stream)> Resources { get; } = new List<(string, MemoryStream)>();

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Assign a dummy output URL required by the API
        resource.OutputUrl = new Aspose.Html.Url("memory://" + Guid.NewGuid().ToString());

        var ms = new MemoryStream();
        resource.Save(ms, context);
        ms.Position = 0;
        Resources.Add((resource.OriginalUrl.Href, ms));
    }

    public override Task HandleResourceAsync(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context, CancellationToken cancellationToken)
    {
        HandleResource(resource, context);
        return Task.CompletedTask;
    }

    public override string HandleResourceReference(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Keep the original reference unchanged
        return resource.OriginalReference;
    }

    public void Dispose()
    {
        foreach (var r in Resources)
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
            string html = "<html><body><img src=\"https://example.com/image.png\" /></body></html>";
            string baseUrl = "https://example.com/";
            var document = new Aspose.Html.HTMLDocument(html, baseUrl);

            using (var handler = new MemoryResourceHandler())
            {
                // Save the document using the custom handler to capture all linked resources
                document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Original);

                string zipPath = Path.Combine(Directory.GetCurrentDirectory(), "resources.zip");
                using (var zip = new ZipArchive(File.Open(zipPath, FileMode.Create), ZipArchiveMode.Create))
                {
                    int index = 0;
                    foreach (var res in handler.Resources)
                    {
                        string entryName;
                        try
                        {
                            var uri = new Uri(res.OriginalUrl);
                            entryName = Path.GetFileName(uri.LocalPath);
                            if (string.IsNullOrEmpty(entryName))
                                entryName = $"resource_{index}";
                        }
                        catch
                        {
                            entryName = $"resource_{index}";
                        }

                        var zipEntry = zip.CreateEntry(entryName);
                        using (var entryStream = zipEntry.Open())
                        {
                            res.Stream.CopyTo(entryStream);
                        }
                        index++;
                    }
                }

                Console.WriteLine($"Resources have been saved to ZIP archive: {zipPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}