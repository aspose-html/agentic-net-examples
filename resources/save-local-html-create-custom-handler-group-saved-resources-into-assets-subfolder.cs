// While saving supplied local HTML, create a custom handler that groups all saved resources into a subfolder named assets.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string inputPath = "sample.html";
            string outputPath = "output.html";
            string assetsFolder = "assets";

            // Ensure assets folder exists
            Directory.CreateDirectory(assetsFolder);

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Hello, Aspose.HTML!</h1>
    <img src=""image.png"" alt=""Sample Image"" />
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
                // Create a placeholder image file referenced by the HTML
                string imagePath = Path.Combine(Path.GetDirectoryName(inputPath) ?? "", "image.png");
                if (!File.Exists(imagePath))
                {
                    // Write a simple 1x1 PNG byte array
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
                }
            }

            // Load the HTML document from the local file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a resource handler that saves all resources into the assets subfolder
            var resourceHandler = new FileSystemResourceHandler(assetsFolder);

            // Save the HTML document using the custom resource handler
            document.Save(resourceHandler, Aspose.Html.Saving.HTMLSaveFormat.Original);

            // Additionally, save the main HTML file to the specified output path
            document.Save(outputPath);

            Console.WriteLine("HTML saved successfully with resources in the \"assets\" folder.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}