// Save supplied local HTML with a custom ResourceHandler that calls Resource.Embed for local images so their references use Base64 data URLs.

using System;
using System.IO;
using Aspose.Html.Saving.ResourceHandlers;

class EmbedResourceHandler : Aspose.Html.Saving.ResourceHandlers.ResourceHandler
{
    private readonly string _outputPath;

    public EmbedResourceHandler(string outputPath)
    {
        _outputPath = outputPath;
    }

    public override void HandleResource(Aspose.Html.Saving.Resource resource, Aspose.Html.Saving.ResourceHandlingContext context)
    {
        // Embed image resources as Base64 data URLs
        if (resource.MimeType.Type == "image")
        {
            resource.Embed(context);
        }
        else
        {
            // Save the main HTML document to the specified output path
            resource.OutputUrl = new Aspose.Html.Url(_outputPath);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";
            string imagePath = "sample.png";

            // Create a minimal PNG image (1x1 pixel, transparent)
            byte[] pngBytes = new byte[]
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
            File.WriteAllBytes(imagePath, pngBytes);

            // Create a simple HTML file referencing the image
            string htmlContent = "<!DOCTYPE html><html><body><h1>Sample</h1><img src=\"sample.png\" alt=\"sample\"/></body></html>";
            File.WriteAllText(inputPath, htmlContent);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Use the custom resource handler to embed images
                var handler = new EmbedResourceHandler(outputPath);
                document.Save(handler);
            }

            Console.WriteLine("HTML saved with embedded images to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}