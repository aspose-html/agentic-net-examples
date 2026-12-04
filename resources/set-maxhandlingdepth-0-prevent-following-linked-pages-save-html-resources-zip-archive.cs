// Set MaxHandlingDepth to 0 to prevent following any linked pages, then save HTML resources to a ZIP archive.

using System;
using System.IO;
using System.IO.Compression;

public sealed class LocalOnlyMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string requestUri = context.Request.RequestUri == null ? string.Empty : context.Request.RequestUri.ToString();
        if (!string.IsNullOrEmpty(requestUri) && !requestUri.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Only local file resources are allowed.");
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string htmlPath = "sample.html";
            string resourcesFolder = "resources";
            string zipPath = "resources.zip";

            // Ensure sample HTML exists
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><img src=\"https://example.com/image.png\" alt=\"Sample Image\"/></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Create output folder for resources
            Directory.CreateDirectory(resourcesFolder);

            // Configure Aspose.HTML to allow only local file resources
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Insert(0, new LocalOnlyMessageHandler());

            // Load HTML document with the configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Save document and its resources to the folder
                var resourceHandler = new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(resourcesFolder);
                document.Save(resourceHandler);
            }

            // Create ZIP archive from the saved resources
            using (FileStream zipStream = new FileStream(zipPath, FileMode.Create))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                foreach (string file in Directory.GetFiles(resourcesFolder, "*", SearchOption.AllDirectories))
                {
                    string entryName = Path.GetRelativePath(resourcesFolder, file);
                    archive.CreateEntryFromFile(file, entryName);
                }
            }

            Console.WriteLine("Resources saved to ZIP archive: " + zipPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}