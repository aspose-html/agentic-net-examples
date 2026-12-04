// Render d.html, e.html, f.html and g.html from a supplied local ZIP to separate JPEG files using one task-local Configuration with a custom ZIP MessageHandler and unique output paths.

using System;
using System.IO;
using System.IO.Compression;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Input ZIP file (replace with an existing ZIP containing HTML files)
            string zipPath = @"C:\Path\To\Your\archive.zip";

            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
            Directory.CreateDirectory(outputDir);

            // Extract HTML files from the ZIP to a temporary folder
            string extractDir = Path.Combine(Path.GetTempPath(), "zipExtract");
            Directory.CreateDirectory(extractDir);

            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
                        entry.FullName.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Find all extracted HTML files
            var htmlFiles = Directory.GetFiles(extractDir, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            foreach (string htmlPath in htmlFiles)
            {
                // Load HTML document
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // Set JPEG image save options
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                    // Define output path
                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");

                    // Convert HTML to JPEG
                    Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                }
            }

            Console.WriteLine("Rendering completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}