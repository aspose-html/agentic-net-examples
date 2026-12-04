// Render html-longlist.html from the ZIP archive to outputs/list.jpg, preserving list formatting.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string zipPath = "html-longlist.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "HTMLLonglistExtract");
            string outputDir = "outputs";
            string outputPath = Path.Combine(outputDir, "list.jpg");

            // Ensure directories exist
            Directory.CreateDirectory(extractDir);
            Directory.CreateDirectory(outputDir);

            // Extract the specific HTML file from the ZIP archive
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("html-longlist.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string htmlPath = Directory.GetFiles(extractDir, "html-longlist.html", SearchOption.AllDirectories)[0];

            // Load the HTML document
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Set up image save options (JPEG format)
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);

                // Convert HTML to JPEG image
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine($"HTML rendered to image successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}