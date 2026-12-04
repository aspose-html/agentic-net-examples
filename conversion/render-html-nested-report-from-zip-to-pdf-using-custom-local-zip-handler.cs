// Render html-nested/report.html from the ZIP archive to outputs/reports/report.pdf using a custom local ZIP handler.

using System;
using System.IO;
using System.IO.Compression;
using Aspose.Html;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string zipPath = "input/archive.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "extracted_html");
            string outputPath = Path.Combine("outputs", "reports", "report.pdf");

            // Ensure output directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Extract the specific HTML file from the ZIP archive
            Directory.CreateDirectory(extractDir);
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("html-nested/report.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string[] htmlFiles = Directory.GetFiles(extractDir, "report.html", SearchOption.AllDirectories);
            if (htmlFiles.Length == 0)
                throw new FileNotFoundException("The HTML file was not found after extraction.");

            string htmlPath = htmlFiles[0];

            // Load HTML document with default configuration
            Configuration configuration = new Configuration();
            using (HTMLDocument document = new HTMLDocument(htmlPath, configuration))
            {
                // Render to PDF
                using (PdfDevice device = new PdfDevice(outputPath))
                {
                    document.RenderTo(device);
                }
            }

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}