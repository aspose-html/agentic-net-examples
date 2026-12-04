// Set JavaScript handling to Save, then archive the HTML and its scripts into a ZIP file using custom ZipResourceHandler.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;
using Aspose.Html.Services;

class ZipResourceHandler : ResourceHandler
{
    private readonly ZipArchive _zip;

    public ZipResourceHandler(ZipArchive zip)
    {
        _zip = zip;
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Determine a safe entry name inside the zip
        string entryName = resource.OriginalReference.TrimStart('/');
        if (string.IsNullOrEmpty(entryName))
        {
            entryName = "index.html";
        }

        // Set the output URL required by Resource.Save
        resource.OutputUrl = new Url("file:///" + entryName);

        // Create zip entry and save the resource into it
        ZipArchiveEntry entry = _zip.CreateEntry(entryName, CompressionLevel.Optimal);
        using (Stream entryStream = entry.Open())
        {
            resource.Save(entryStream, context);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML and JavaScript files
            string htmlPath = "sample.html";
            string scriptPath = "script.js";

            File.WriteAllText(htmlPath,
                "<!DOCTYPE html><html><head><script src=\"script.js\"></script></head><body><h1>Hello, Aspose.HTML!</h1></body></html>");
            File.WriteAllText(scriptPath, "console.log('Script executed');");

            // Create configuration and set JavaScript handling to Save
            Configuration configuration = new Configuration();
            // No direct JavaScript handling on configuration; it will be set via save options

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(htmlPath, configuration))
            {
                // Prepare save options with JavaScript handling set to Save
                HTMLSaveOptions saveOptions = new HTMLSaveOptions();
                saveOptions.ResourceHandlingOptions.JavaScript = ResourceHandling.Save;

                // Create ZIP archive and custom resource handler
                string zipPath = "output.zip";
                using (FileStream zipStream = File.Open(zipPath, FileMode.Create))
                using (ZipArchive zipArchive = new ZipArchive(zipStream, ZipArchiveMode.Create))
                {
                    ZipResourceHandler handler = new ZipResourceHandler(zipArchive);

                    // Save the document and its resources using the custom handler
                    document.Save(handler, saveOptions);
                }
            }

            Console.WriteLine("HTML and its JavaScript resources have been archived to output.zip");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}