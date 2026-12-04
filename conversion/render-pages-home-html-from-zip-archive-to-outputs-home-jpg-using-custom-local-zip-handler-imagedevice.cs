// Render pages/home.html from the ZIP archive to outputs/home.jpg using a custom local ZIP handler and ImageDevice.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string zipPath = Path.Combine(Path.GetTempPath(), "sample.zip");
            string extractDir = Path.Combine(Path.GetTempPath(), "extracted");
            string outputPath = Path.Combine(Path.GetTempPath(), "outputs", "home.jpg");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a minimal HTML file content
            string htmlContent = "<!DOCTYPE html><html><head><title>Home</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Create a ZIP archive with pages/home.html entry
            using (FileStream zipToCreate = new FileStream(zipPath, FileMode.Create, FileAccess.Write))
            using (ZipArchive archive = new ZipArchive(zipToCreate, ZipArchiveMode.Update))
            {
                ZipArchiveEntry entry = archive.CreateEntry("pages/home.html");
                using (Stream entryStream = entry.Open())
                using (StreamWriter writer = new StreamWriter(entryStream))
                {
                    writer.Write(htmlContent);
                }
            }

            // Extract only pages/home.html from the ZIP archive
            Directory.CreateDirectory(extractDir);
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("home.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string htmlPath = Directory.GetFiles(extractDir, "home.html", SearchOption.AllDirectories)[0];

            // Load the HTML document with a configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Render the document to an image file
                Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(outputPath);
                document.RenderTo(device);
            }

            Console.WriteLine("Rendering completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}