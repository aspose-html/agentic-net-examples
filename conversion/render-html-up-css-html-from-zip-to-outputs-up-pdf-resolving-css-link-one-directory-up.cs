// Render html-up.css.html from the ZIP archive to outputs/up.pdf, resolving CSS link one directory up.

using System;
using System.IO;
using System.IO.Compression;

namespace HTMLToPdfExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Path to the ZIP archive containing the HTML and CSS files
                string zipPath = "sample.zip";

                // Temporary directory for extraction
                string extractDir = Path.Combine(Path.GetTempPath(), "HTMLExtract");
                Directory.CreateDirectory(extractDir);

                // Extract all entries preserving directory structure
                using (FileStream zipStream = File.OpenRead(zipPath))
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        string entryFolder = Path.GetDirectoryName(entryPath);
                        if (!string.IsNullOrEmpty(entryFolder))
                            Directory.CreateDirectory(entryFolder);
                        entry.ExtractToFile(entryPath, true);
                    }
                }

                // Locate the specific HTML file inside the extracted content
                string htmlPath = Directory.GetFiles(extractDir, "html-up.css.html", SearchOption.AllDirectories)[0];

                // Output PDF path
                string outputPdfPath = Path.Combine("outputs", "up.pdf");
                Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath));

                // Configure Aspose.HTML
                var configuration = new Aspose.Html.Configuration();

                // Load the HTML document with the configuration
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                {
                    // Render to PDF
                    using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdfPath))
                    {
                        document.RenderTo(device);
                    }
                }

                Console.WriteLine("PDF generated at: " + outputPdfPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}