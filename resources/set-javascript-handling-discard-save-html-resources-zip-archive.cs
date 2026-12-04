// Set JavaScript handling to Discard, then save the HTML and its resources into a ZIP archive.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string zipPath = "output.zip";
            string tempDir = Path.Combine(Path.GetTempPath(), "HTMLResources");
            string htmlFilePath = Path.Combine(tempDir, "sample.html");

            // Ensure clean temp directory
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, true);
            Directory.CreateDirectory(tempDir);

            // Create a minimal HTML file with a script and an image
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <title>Sample</title>
    <script src='script.js'></script>
</head>
<body>
    <h1>Hello World</h1>
    <img src='image.png' alt='Sample Image' />
</body>
</html>";
            File.WriteAllText(htmlFilePath, htmlContent);

            // Create dummy resources referenced by the HTML
            File.WriteAllText(Path.Combine(tempDir, "script.js"), "console.log('Hello');");
            // Create a simple PNG file (1x1 pixel) using raw bytes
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
            File.WriteAllBytes(Path.Combine(tempDir, "image.png"), pngBytes);

            // Configuration (default)
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFilePath, configuration))
            {
                // Set JavaScript handling to Discard via HTMLSaveOptions
                Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
                saveOptions.ResourceHandlingOptions.JavaScript = Aspose.Html.Saving.ResourceHandling.Discard;

                // Use FileSystemResourceHandler to save resources to the temp directory
                Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler resourceHandler =
                    new Aspose.Html.Saving.ResourceHandlers.FileSystemResourceHandler(tempDir);

                // Save HTML and its resources
                document.Save(resourceHandler, saveOptions);
            }

            // Create ZIP archive from the temporary directory
            if (File.Exists(zipPath))
                File.Delete(zipPath);
            ZipFile.CreateFromDirectory(tempDir, zipPath, CompressionLevel.Optimal, false);

            Console.WriteLine($"HTML and resources have been saved to ZIP archive: {zipPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}