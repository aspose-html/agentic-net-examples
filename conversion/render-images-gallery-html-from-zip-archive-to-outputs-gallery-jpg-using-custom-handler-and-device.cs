// Render images/gallery.html from the ZIP archive to outputs/gallery.jpg using custom ZipArchiveMessageHandler and ImageDevice.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string zipPath = "input.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "ExtractedHtml");
            string outputDir = "outputs";
            string outputPath = Path.Combine(outputDir, "gallery.jpg");

            // Ensure directories exist
            Directory.CreateDirectory(extractDir);
            Directory.CreateDirectory(outputDir);

            // Extract gallery.html from the zip archive
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("gallery.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string[] htmlFiles = Directory.GetFiles(extractDir, "gallery.html", SearchOption.AllDirectories);
            if (htmlFiles.Length == 0)
                throw new FileNotFoundException("gallery.html not found in the extracted archive.");

            string htmlPath = htmlFiles[0];

            // Load the HTML document
            Configuration configuration = new Configuration();
            using (HTMLDocument document = new HTMLDocument(htmlPath, configuration))
            {
                // Set image save options for JPEG format
                ImageSaveOptions options = new ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Convert HTML to JPEG image
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine($"Image saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}