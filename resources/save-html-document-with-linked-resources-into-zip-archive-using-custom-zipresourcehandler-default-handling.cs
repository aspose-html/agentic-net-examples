// Save an HTML document with linked resources into a ZIP archive using custom ZipResourceHandler with default handling.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Saving;
using Aspose.Html;

public sealed class ZipResourceHandler : ResourceHandler
{
    private readonly ZipArchive _zipArchive;

    public ZipResourceHandler(ZipArchive zipArchive)
    {
        _zipArchive = zipArchive ?? throw new ArgumentNullException(nameof(zipArchive));
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        if (resource == null) throw new ArgumentNullException(nameof(resource));

        // Generate a unique output URL for the resource
        resource.OutputUrl = new Aspose.Html.Url("zip://" + Guid.NewGuid().ToString());

        // Use the original reference as the entry name (sanitize if needed)
        string entryName = resource.OriginalReference;
        if (string.IsNullOrEmpty(entryName))
        {
            entryName = resource.OutputUrl.Href;
        }

        // Ensure entry name does not contain invalid path characters
        entryName = entryName.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);

        // Create zip entry
        ZipArchiveEntry entry = _zipArchive.CreateEntry(entryName, CompressionLevel.Optimal);
        using (Stream entryStream = entry.Open())
        {
            resource.Save(entryStream, context);
        }
    }

    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Return the URL that will be used in the saved HTML
        return resource.OutputUrl.Href;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string zipPath = "output.zip";
            string workDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlZipExample");
            Directory.CreateDirectory(workDir);

            // Sample HTML and CSS files
            string htmlPath = Path.Combine(workDir, "index.html");
            string cssPath = Path.Combine(workDir, "style.css");

            File.WriteAllText(htmlPath,
                "<!DOCTYPE html>\n" +
                "<html>\n" +
                "<head>\n" +
                "    <link rel=\"stylesheet\" href=\"style.css\" />\n" +
                "</head>\n" +
                "<body>\n" +
                "    <h1>Hello, Aspose.HTML!</h1>\n" +
                "</body>\n" +
                "</html>");

            File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");

            // Create ZIP archive and custom resource handler
            using (FileStream zipStream = new FileStream(zipPath, FileMode.Create, FileAccess.ReadWrite))
            using (ZipArchive zipArchive = new ZipArchive(zipStream, ZipArchiveMode.Create, leaveOpen: true))
            {
                var zipHandler = new ZipResourceHandler(zipArchive);

                // Configuration (default)
                var configuration = new Aspose.Html.Configuration();

                // Load HTML document
                using (var document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                {
                    // Save document and its linked resources into the ZIP using the custom handler
                    document.Save(zipHandler, Aspose.Html.Saving.HTMLSaveFormat.Original);
                }
            }

            Console.WriteLine($"HTML document and resources have been saved to ZIP archive: {zipPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}