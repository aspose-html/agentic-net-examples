// While saving supplied local HTML, use a custom ResourceHandler to rename image files with an "img_" prefix during the save operation.

using System;
using System.IO;

class MyResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputDir;

    public MyResourceHandler(string outputDir)
    {
        _outputDir = outputDir;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        try
        {
            string originalFileName = Path.GetFileName(resource.OriginalUrl.Href);
            string newFileName = resource.MimeType.Type == "image"
                ? "img_" + originalFileName
                : originalFileName;

            string outputPath = Path.Combine(_outputDir, newFileName);
            resource.OutputUrl = new Aspose.Html.Url(outputPath);

            using (FileStream stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                resource.Save(stream, context);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling resource '{resource.OriginalUrl.Href}': {ex.Message}");
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input HTML and image
            string inputDir = "input";
            Directory.CreateDirectory(inputDir);
            string imagePath = Path.Combine(inputDir, "image.png");
            if (!File.Exists(imagePath))
            {
                // Write a minimal PNG header (1x1 transparent pixel)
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

            string htmlContent = "<html><body><h1>Sample HTML</h1><img src=\"image.png\" /></body></html>";
            string baseUri = new Aspose.Html.Url(Path.GetFullPath(inputDir) + Path.DirectorySeparatorChar).Href;

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Prepare output directory
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            // Save HTML with custom resource handler to rename images
            MyResourceHandler handler = new MyResourceHandler(outputDir);
            document.Save(handler, Aspose.Html.Saving.HTMLSaveFormat.Original);

            Console.WriteLine("HTML saved successfully with renamed image resources.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}