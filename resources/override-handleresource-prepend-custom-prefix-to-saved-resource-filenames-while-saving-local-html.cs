// While saving supplied local HTML, override HandleResource to prepend a custom prefix to all saved resource filenames.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class CustomResourceHandler : ResourceHandler
{
    private readonly string _outputFolder;
    private readonly string _prefix;
    private readonly string _mainOutputPath;

    public CustomResourceHandler(string mainOutputPath, string prefix)
    {
        _mainOutputPath = mainOutputPath;
        _prefix = prefix;
        _outputFolder = Path.GetDirectoryName(mainOutputPath);
    }

    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        string fileName;
        if (string.IsNullOrEmpty(resource.OriginalUrl?.Pathname))
        {
            // Main HTML document
            fileName = Path.GetFileName(_mainOutputPath);
        }
        else
        {
            string originalName = Path.GetFileName(resource.OriginalUrl.Pathname);
            fileName = _prefix + originalName;
        }

        string fullPath = Path.Combine(_outputFolder, fileName);
        var outputUrl = new Url(fullPath);
        resource.OutputUrl = outputUrl;

        using (var stream = File.OpenWrite(fullPath))
        {
            resource.Save(stream, context);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input HTML and a dummy image
            string inputPath = "sample.html";
            string imagePath = "image.png";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><body><h1>Sample</h1><img src=\"image.png\" /></body></html>");
            }

            if (!File.Exists(imagePath))
            {
                // Create a minimal PNG file (1x1 pixel)
                byte[] pngHeader = new byte[]
                {
                    0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,
                    0x00,0x00,0x00,0x0D,0x49,0x48,0x44,0x52,
                    0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,
                    0x08,0x02,0x00,0x00,0x00,0x90,0x77,0x53,
                    0xDE,0x00,0x00,0x00,0x0A,0x49,0x44,0x41,
                    0x54,0x08,0xD7,0x63,0x60,0x00,0x00,0x00,
                    0x02,0x00,0x01,0xE2,0x21,0xBC,0x33,0x00,
                    0x00,0x00,0x00,0x49,0x45,0x4E,0x44,0xAE,
                    0x42,0x60,0x82
                };
                File.WriteAllBytes(imagePath, pngHeader);
            }

            // Load the HTML document
            var document = new HTMLDocument(inputPath);

            // Set up save options
            var options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Create custom resource handler to prepend prefix to filenames
            var handler = new CustomResourceHandler(outputPath, "custom_");

            // Save the document with custom resource handling
            document.Save(handler, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}