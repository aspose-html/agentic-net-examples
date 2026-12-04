// Set ResourceHandlingOptions.MaxHandlingDepth to 1 and save the HTML document to a ZIP file via custom ZipResourceHandler.

public sealed class ZipResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler, System.IDisposable
{
    private readonly System.IO.FileStream _zipStream;
    private readonly System.IO.Compression.ZipArchive _zipArchive;

    public ZipResourceHandler(string zipPath)
    {
        _zipStream = System.IO.File.Open(zipPath, System.IO.FileMode.Create, System.IO.FileAccess.Write, System.IO.FileShare.None);
        _zipArchive = new System.IO.Compression.ZipArchive(_zipStream, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string entryName = resource.OriginalReference;
        if (string.IsNullOrEmpty(entryName))
        {
            entryName = "resource";
        }
        entryName = entryName.TrimStart('/', '\\');

        var entry = _zipArchive.CreateEntry(entryName, System.IO.Compression.CompressionLevel.Optimal);
        using (var entryStream = entry.Open())
        using (var tempStream = new System.IO.MemoryStream())
        {
            resource.Save(tempStream, context);
            tempStream.Position = 0;
            tempStream.CopyTo(entryStream);
        }
    }

    public void Dispose()
    {
        _zipArchive?.Dispose();
        _zipStream?.Dispose();
    }
}

public sealed class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            string zipPath = "output.zip";

            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 1;

            using (var handler = new ZipResourceHandler(zipPath))
            using (var document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                document.Save(handler, options);
            }

            System.Console.WriteLine("HTML document saved to ZIP file successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}