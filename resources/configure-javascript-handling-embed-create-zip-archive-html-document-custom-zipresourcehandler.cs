// Configure JavaScript handling to Embed and create a ZIP archive of the HTML document using custom ZipResourceHandler.

using System;
using System.IO;
using System.IO.Compression;

class ZipResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly ZipArchive _archive;

    public ZipResourceHandler(ZipArchive archive)
    {
        _archive = archive;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string entryName = resource.OriginalUrl.Href.TrimStart('/');
        if (string.IsNullOrEmpty(entryName))
        {
            entryName = "resource";
        }

        var entry = _archive.CreateEntry(entryName, CompressionLevel.Optimal);
        using (var entryStream = entry.Open())
        {
            resource.Save(entryStream, context);
        }

        resource.OutputUrl = new Aspose.Html.Url("zip:///" + entryName);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string jsPath = "script.js";

            File.WriteAllText(jsPath, "console.log('Hello from external JS');");
            File.WriteAllText(htmlPath,
                "<!DOCTYPE html><html><head><script src=\"script.js\"></script></head><body><h1>Sample</h1></body></html>");

            string zipPath = "output.zip";

            using (FileStream zipStream = File.Open(zipPath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                var configuration = new Aspose.Html.Configuration();

                var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Embed;

                var zipHandler = new ZipResourceHandler(archive);

                using (var document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                {
                    document.Save(zipHandler, saveOptions);
                }
            }

            Console.WriteLine("HTML document and its resources have been saved into the ZIP archive successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}