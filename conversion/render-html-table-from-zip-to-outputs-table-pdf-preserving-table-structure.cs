// Render html-table.html from the ZIP archive to outputs/table.pdf, preserving table structure.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Paths
            string zipPath = "input/archive.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "HTMLExtract");
            string outputPath = "outputs/table.pdf";

            // Ensure directories exist
            Directory.CreateDirectory(extractDir);
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Extract the specific HTML file from the ZIP archive
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith("html-table.html", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Locate the extracted HTML file
            string[] htmlFiles = Directory.GetFiles(extractDir, "html-table.html", SearchOption.AllDirectories);
            if (htmlFiles.Length == 0)
                throw new FileNotFoundException("html-table.html not found in the extracted archive.");

            string htmlPath = htmlFiles[0];

            // Load HTML document with default configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Render to PDF
                Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath);
                document.RenderTo(device);
            }

            Console.WriteLine("PDF successfully created at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}