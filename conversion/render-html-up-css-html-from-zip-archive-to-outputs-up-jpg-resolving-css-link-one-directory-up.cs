// Render html-up.css.html from the ZIP archive to outputs/up.jpg, resolving CSS link one directory up.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string zipPath = @"C:\Temp\sample.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "HTMLUpExtract");
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "outputs");
            string outputPath = Path.Combine(outputDir, "up.jpg");

            // Ensure directories exist
            Directory.CreateDirectory(extractDir);
            Directory.CreateDirectory(outputDir);

            // Extract the specific HTML file from the ZIP archive
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("html-up.css.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string[] htmlFiles = Directory.GetFiles(extractDir, "html-up.css.html", SearchOption.AllDirectories);
            if (htmlFiles.Length == 0)
                throw new FileNotFoundException("HTML file not found in the extracted archive.");

            string htmlPath = htmlFiles[0];

            // Load the HTML document with default configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Render to JPEG image
                using (ImageDevice device = new ImageDevice(outputPath))
                {
                    document.RenderTo(device);
                }
            }

            Console.WriteLine($"Rendered image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}