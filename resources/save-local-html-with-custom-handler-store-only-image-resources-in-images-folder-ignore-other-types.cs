// While saving supplied local HTML, create a custom ResourceHandler that saves only image resources to an "images" folder, ignoring other types.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class ImageOnlyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _imagesFolder;

    public ImageOnlyResourceHandler(string outputRoot)
    {
        _imagesFolder = Path.Combine(outputRoot, "images");
        Directory.CreateDirectory(_imagesFolder);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Save only image resources
        if (resource.MimeType.Type.Equals("image", StringComparison.OrdinalIgnoreCase))
        {
            string fileName = Path.GetFileName(resource.OriginalUrl.Href);
            string outputPath = Path.Combine(_imagesFolder, fileName);
            resource.OutputUrl = new Aspose.Html.Url(outputPath);

            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(fs, context);
            }
        }
        // Other resources are ignored
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input files
            string inputFolder = "input";
            Directory.CreateDirectory(inputFolder);
            string htmlPath = Path.Combine(inputFolder, "sample.html");
            string imagePath = Path.Combine(inputFolder, "sample.png");

            // Minimal 1x1 PNG (transparent)
            byte[] pngBytes = new byte[]
            {
                0x89,0x50,0x4E,0x47,0x0D,0x0A,0x1A,0x0A,
                0x00,0x00,0x00,0x0D,0x49,0x48,0x44,0x52,
                0x00,0x00,0x00,0x01,0x00,0x00,0x00,0x01,
                0x08,0x06,0x00,0x00,0x00,0x1F,0x15,0xC4,
                0x89,0x00,0x00,0x00,0x0A,0x49,0x44,0x41,
                0x54,0x78,0x9C,0x63,0x60,0x00,0x00,0x00,
                0x02,0x00,0x01,0xE2,0x21,0xBC,0x33,0x00,
                0x00,0x00,0x00,0x49,0x45,0x4E,0x44,0xAE,
                0x42,0x60,0x82
            };
            File.WriteAllBytes(imagePath, pngBytes);

            string htmlContent = $"<html><body><h1>Sample</h1><img src=\"{Path.GetFileName(imagePath)}\" alt=\"Sample Image\"/></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set up output folder
            string outputFolder = "output";
            Directory.CreateDirectory(outputFolder);
            string resultHtmlPath = Path.Combine(outputFolder, "result.html");

            // Configure save options
            Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 0;

            // Use custom resource handler to save only images
            ImageOnlyResourceHandler handler = new ImageOnlyResourceHandler(outputFolder);
            document.Save(handler, options); // Process resources

            // Save the main HTML document
            document.Save(resultHtmlPath, options);

            Console.WriteLine("HTML saved to: " + resultHtmlPath);
            Console.WriteLine("Images saved to: " + Path.Combine(outputFolder, "images"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}