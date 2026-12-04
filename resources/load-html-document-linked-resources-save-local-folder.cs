// Load an HTML document containing linked resources and save it to a local folder using FileSystemResourceHandler.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare input and output folders
            string inputFolder = Path.Combine(Directory.GetCurrentDirectory(), "input");
            string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create sample resources
            string cssPath = Path.Combine(inputFolder, "style.css");
            File.WriteAllText(cssPath, "body { background-color: #f0f0f0; }");

            string imgPath = Path.Combine(inputFolder, "image.png");
            // Minimal PNG header (1x1 transparent pixel)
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
            File.WriteAllBytes(imgPath, pngBytes);

            // Create sample HTML linking the resources
            string htmlPath = Path.Combine(inputFolder, "sample.html");
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <link rel=""stylesheet"" href=""style.css"">
</head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <img src=""image.png"" alt=""Sample Image""/>
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(htmlPath);

            // Configure save options
            HTMLSaveOptions options = new HTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            // Use FileSystemResourceHandler to save document and its linked resources
            FileSystemResourceHandler handler = new FileSystemResourceHandler(outputFolder);
            document.Save(handler, options);

            Console.WriteLine("HTML document and linked resources saved to: " + outputFolder);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}