// Render images/gallery.html from the ZIP archive to outputs/gallery.pdf using custom ZipArchiveMessageHandler and PdfDevice.

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string zipPath = "images/gallery.zip";
                string extractDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "galleryExtract");
                System.IO.Directory.CreateDirectory(extractDir);
                using (System.IO.FileStream zipStream = System.IO.File.OpenRead(zipPath))
                using (System.IO.Compression.ZipArchive archive = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Read))
                {
                    foreach (System.IO.Compression.ZipArchiveEntry entry in archive.Entries)
                    {
                        if (string.IsNullOrEmpty(entry.Name))
                        {
                            continue; // skip directories
                        }
                        string entryPath = System.IO.Path.Combine(extractDir, entry.FullName);
                        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(entryPath));
                        using (var entryStream = entry.Open())
                        using (var fileStream = System.IO.File.Create(entryPath))
                        {
                            entryStream.CopyTo(fileStream);
                        }
                    }
                }

                string[] htmlFiles = System.IO.Directory.GetFiles(extractDir, "*.html", System.IO.SearchOption.AllDirectories);
                if (htmlFiles.Length == 0)
                {
                    htmlFiles = System.IO.Directory.GetFiles(extractDir, "*.htm", System.IO.SearchOption.AllDirectories);
                }
                if (htmlFiles.Length == 0)
                {
                    throw new System.IO.FileNotFoundException("No HTML file found after ZIP extraction.");
                }
                string htmlPath = htmlFiles[0];
                string outputPath = "outputs/gallery.pdf";
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outputPath));

                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                {
                    using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
                    {
                        document.RenderTo(device);
                    }
                }

                System.Console.WriteLine("PDF generated at: " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.Error.WriteLine("Error: " + ex.Message);
            }
        }
    }
}