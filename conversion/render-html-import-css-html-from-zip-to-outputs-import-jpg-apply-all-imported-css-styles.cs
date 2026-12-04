// Render html-import.css.html from the ZIP archive to outputs/import.jpg, applying all imported CSS styles.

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
            // Prepare sample ZIP with an HTML file
            string zipPath = Path.Combine(Path.GetTempPath(), "sample_input.zip");
            string htmlFileName = "html-import.css.html";
            string tempHtmlDir = Path.Combine(Path.GetTempPath(), "zipcontent");
            Directory.CreateDirectory(tempHtmlDir);
            string htmlFilePath = Path.Combine(tempHtmlDir, htmlFileName);
            File.WriteAllText(htmlFilePath, "<!DOCTYPE html><html><body><h1>Sample</h1></body></html>");

            // Create ZIP archive
            using (FileStream zipStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                archive.CreateEntryFromFile(htmlFilePath, htmlFileName);
            }

            // Extraction directory
            string extractDir = Path.Combine(Path.GetTempPath(), "html_import");
            Directory.CreateDirectory(extractDir);

            // Extract the specific HTML file from the ZIP archive
            using (FileStream zipReadStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipReadStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(htmlFileName, StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string htmlPath = Directory.GetFiles(extractDir, htmlFileName, SearchOption.AllDirectories)[0];

            // Load the HTML document with default configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Prepare image rendering options
                Aspose.Html.Rendering.Image.ImageRenderingOptions options = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
                options.Format = Aspose.Html.Rendering.Image.ImageFormat.Jpeg;

                // Output path
                string outputPath = Path.Combine("outputs", "import.jpg");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

                // Render to image (constructor expects options first, then output path)
                using (Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath))
                {
                    document.RenderTo(device);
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