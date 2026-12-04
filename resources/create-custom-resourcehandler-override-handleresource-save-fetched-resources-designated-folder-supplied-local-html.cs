// While saving supplied local HTML, create a custom ResourceHandler that overrides HandleResource to save each fetched resource into a designated folder.

using System;
using System.IO;
using Aspose.Html.Saving.ResourceHandlers;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public MyResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        Directory.CreateDirectory(_outputFolder);

        string fileName = Path.GetFileName(resource.OriginalUrl.Pathname);
        if (string.IsNullOrEmpty(fileName))
        {
            fileName = Guid.NewGuid().ToString() + ".bin";
        }

        string fullPath = Path.Combine(_outputFolder, fileName);
        string urlPath = "file:///" + fullPath.Replace("\\", "/");

        resource.OutputUrl = new Aspose.Html.Url(urlPath);

        using (FileStream fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(fs, context);
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML and a dummy image
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Input");
            Directory.CreateDirectory(inputFolder);
            string htmlPath = Path.Combine(inputFolder, "sample.html");
            string imagePath = Path.Combine(inputFolder, "sample.png");

            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Test</h1><img src=\"sample.png\" alt=\"Sample Image\"/></body></html>");
            }

            if (!File.Exists(imagePath))
            {
                // Write a minimal PNG header (1x1 pixel transparent)
                byte[] pngHeader = new byte[]
                {
                    0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,
                    0x00,0x00,0x00,0x0D,0x49,0x48,0x44,0x52,
                    0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,
                    0x08,0x06,0x00,0x00,0x00,0x1F,0x15,0xC4,
                    0x89,0x00,0x00,0x00,0x0A,0x49,0x44,0x41,
                    0x54,0x78,0x9C,0x63,0x00,0x01,0x00,0x00,
                    0x05,0x00,0x01,0x0D,0x0A,0x2D,0xB4,0x00,
                    0x00,0x00,0x00,0x49,0x45,0x4E,0x44,0xAE,
                    0x42,0x60,0x82
                };
                File.WriteAllBytes(imagePath, pngHeader);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set up save options
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Output folder for resources
            string resourcesOutputFolder = Path.Combine(Directory.GetCurrentDirectory(), "SavedResources");

            // Save HTML with custom resource handler
            document.Save(new MyResourceHandler(resourcesOutputFolder), options);

            Console.WriteLine("HTML saved and resources extracted to: " + resourcesOutputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}