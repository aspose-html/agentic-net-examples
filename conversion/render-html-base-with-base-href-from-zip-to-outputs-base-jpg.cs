// Render html-base.html containing a <base href> tag from the ZIP archive to outputs/base.jpg.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Paths
            string zipPath = "input.zip";
            string extractDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AsposeHtmlExtract");
            System.IO.Directory.CreateDirectory(extractDir);

            // Extract html-base.html from the ZIP archive
            using (FileStream zipStream = System.IO.File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("html-base.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = System.IO.Path.Combine(extractDir, entry.FullName);
                        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string htmlPath = System.IO.Directory.GetFiles(extractDir, "html-base.html", SearchOption.AllDirectories)[0];

            // Load the HTML document
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Define output image path
                string outputPath = System.IO.Path.Combine(extractDir, "base.jpg");

                // Render to JPEG image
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