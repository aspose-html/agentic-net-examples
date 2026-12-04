// Render html-with-images.html from the ZIP archive to outputs/css.jpg, embedding images from sibling folders.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string zipPath = "html-with-images.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "HTMLExtract");
            string outputPath = Path.Combine("outputs", "css.jpg");

            // Ensure directories exist
            Directory.CreateDirectory(extractDir);
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Extract all entries from the ZIP archive
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    // Extract every entry
                    string entryPath = Path.Combine(extractDir, entry.FullName);
                    Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                    entry.ExtractToFile(entryPath, true);
                }
            }

            // Locate the HTML file
            string htmlPath = Directory.GetFiles(extractDir, "html-with-images.html", SearchOption.AllDirectories)[0];

            // Load HTML document with default configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Prepare image save options (JPEG)
                Aspose.Html.Saving.ImageSaveOptions imgOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

                // Convert HTML to JPEG image
                Aspose.Html.Converters.Converter.ConvertHTML(document, imgOptions, outputPath);
            }

            Console.WriteLine("Rendering completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}