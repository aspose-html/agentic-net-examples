// Create a script that processes a list of ZIP files, extracts HTML, and converts each to PDF.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Base working directory
            string baseDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlZipExample");
            Directory.CreateDirectory(baseDir);

            // Create a sample ZIP file containing one HTML file
            string sampleZipPath = Path.Combine(baseDir, "sample.zip");
            string sampleHtmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            using (FileStream zipCreateStream = File.Create(sampleZipPath))
            using (ZipArchive zipCreateArchive = new ZipArchive(zipCreateStream, ZipArchiveMode.Create))
            {
                ZipArchiveEntry htmlEntry = zipCreateArchive.CreateEntry("sample.html");
                using (Stream entryStream = htmlEntry.Open())
                using (StreamWriter writer = new StreamWriter(entryStream))
                {
                    writer.Write(sampleHtmlContent);
                }
            }

            // List of ZIP files to process
            string[] zipPaths = new string[] { sampleZipPath };

            foreach (string zipPath in zipPaths)
            {
                // Directory to extract HTML files
                string extractDir = Path.Combine(baseDir, "extracted", Path.GetFileNameWithoutExtension(zipPath));
                Directory.CreateDirectory(extractDir);

                // Extract HTML files from the ZIP
                using (FileStream zipReadStream = File.OpenRead(zipPath))
                using (ZipArchive zipArchive = new ZipArchive(zipReadStream, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in zipArchive.Entries)
                    {
                        if (entry.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
                        {
                            string entryPath = Path.Combine(extractDir, entry.FullName);
                            Directory.CreateDirectory(Path.GetDirectoryName(entryPath));
                            entry.ExtractToFile(entryPath, true);
                        }
                    }
                }

                // Convert each extracted HTML file to PDF
                foreach (string htmlFile in Directory.GetFiles(extractDir, "*.html", SearchOption.AllDirectories))
                {
                    string pdfPath = Path.ChangeExtension(htmlFile, ".pdf");
                    Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                    using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFile, configuration))
                    using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath))
                    {
                        document.RenderTo(device);
                    }
                }
            }

            Console.WriteLine("Processing completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}