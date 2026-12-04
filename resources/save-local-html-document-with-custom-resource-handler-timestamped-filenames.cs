// While saving supplied local HTML, use a custom ResourceHandler to save each resource with a timestamped filename during document save.

using System;
using System.IO;
using Aspose.Html.Saving.ResourceHandlers;

class TimestampedResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputFolder;

    public TimestampedResourceHandler(string outputFolder)
    {
        _outputFolder = outputFolder;
        Directory.CreateDirectory(_outputFolder);
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        string originalName = Path.GetFileName(resource.OriginalReference);
        if (string.IsNullOrEmpty(originalName))
            originalName = "resource";

        string fileName = $"{timestamp}_{originalName}";
        string outputPath = Path.Combine(_outputFolder, fileName);

        using (FileStream stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(stream, context);
        }

        resource.OutputUrl = new Aspose.Html.Url(outputPath);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputFolder = "output_resources";

            // Create minimal sample HTML if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1><img src=\"image.png\" alt=\"Sample Image\"/></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Create a dummy image file referenced by the HTML
            string imagePath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "image.png");
            if (!File.Exists(imagePath))
            {
                // Write a minimal PNG header (empty image)
                byte[] pngHeader = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };
                File.WriteAllBytes(imagePath, pngHeader);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var handler = new TimestampedResourceHandler(outputFolder);
                document.Save(handler);
            }

            Console.WriteLine("Document saved with timestamped resources in folder: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}