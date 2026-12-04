// Render doc1.html and doc2.html from a supplied local ZIP to separate PDF files using one task-local Configuration with a custom ZIP MessageHandler and unique output paths.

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
            string zipPath = @"C:\Temp\input.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "ZipExtract_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(extractDir);

            // Extract ZIP
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
                        entry.FullName.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Find HTML files
            string[] htmlFiles = Directory.GetFiles(extractDir, "*.html", SearchOption.AllDirectories);
            if (htmlFiles.Length < 2)
                throw new FileNotFoundException("Required HTML files not found in the ZIP archive.");

            // Use a single configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Process each HTML file
            foreach (string htmlPath in htmlFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(htmlPath);
                string outputPdf = Path.Combine(Directory.GetCurrentDirectory(), fileName + ".pdf");

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdf))
                {
                    document.RenderTo(device);
                }

                Console.WriteLine($"Rendered '{htmlPath}' to '{outputPdf}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}