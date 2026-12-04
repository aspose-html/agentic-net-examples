// Render html-nested/image.html from the ZIP archive to outputs/images/image.jpg using a custom local ZIP handler.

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
            // Define paths
            string zipPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.zip");
            string extractDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlExtract");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "outputs", "images", "image.jpg");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create a sample ZIP with the required HTML if it does not exist
            if (!File.Exists(zipPath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(zipPath));
                using (FileStream zipToCreate = File.Open(zipPath, FileMode.Create))
                using (ZipArchive archive = new ZipArchive(zipToCreate, ZipArchiveMode.Update))
                {
                    ZipArchiveEntry entry = archive.CreateEntry("html-nested/image.html");
                    using (Stream entryStream = entry.Open())
                    using (StreamWriter writer = new StreamWriter(entryStream))
                    {
                        writer.Write("<html><body><h1>Hello from ZIP</h1></body></html>");
                    }
                }
            }

            // Extract the specific HTML file from the ZIP
            Directory.CreateDirectory(extractDir);
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("image.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string[] htmlFiles = Directory.GetFiles(extractDir, "image.html", SearchOption.AllDirectories);
            if (htmlFiles.Length == 0)
                throw new FileNotFoundException("HTML file not found after extraction.");

            string htmlPath = htmlFiles[0];

            // Load the HTML document
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Set up image rendering options for JPEG
                ImageRenderingOptions imgOptions = new ImageRenderingOptions();
                imgOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Jpeg;

                // Render to image file
                using (ImageDevice imgDevice = new ImageDevice(imgOptions, outputPath))
                {
                    document.RenderTo(imgDevice);
                }
            }

            Console.WriteLine("Image rendered successfully to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}