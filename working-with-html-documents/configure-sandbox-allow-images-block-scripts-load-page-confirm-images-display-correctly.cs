// Configure sandbox to allow images but block scripts, load a page, and confirm images display correctly.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal PNG image (1x1 pixel, transparent)
            string imagePath = "sample.png";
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

            // Create simple HTML that references the image
            string htmlPath = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Image Test</title></head>
<body>
    <h1>Image Display Test</h1>
    <img src=""sample.png"" alt=""Test Image"" />
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Configure sandbox: allow images, block scripts
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Images; // allow images
            // Scripts are not added to the security flags, thus blocked

            // Load the HTML document with the sandbox configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Verify that images are present in the document
                Aspose.Html.Collections.HTMLCollection images = document.Images;
                int imageCount = images.Length;
                Console.WriteLine($"Image count in document: {imageCount}");

                // Optionally, print the src attribute of each image
                for (int i = 0; i < imageCount; i++)
                {
                    var imgElement = images[i] as Aspose.Html.HTMLElement;
                    if (imgElement != null)
                    {
                        string src = imgElement.GetAttribute("src");
                        Console.WriteLine($"Image {i + 1} src: {src}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}