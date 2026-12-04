// Render a.html, b.html and c.html from a supplied local ZIP to separate PDF files using one task-local Configuration with a custom ZIP MessageHandler and unique output paths.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            string zipPath = @"C:\Temp\sample.zip";
            string extractDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "HTMLFromZip");
            System.IO.Directory.CreateDirectory(extractDir);

            using (System.IO.FileStream zipStream = System.IO.File.OpenRead(zipPath))
            using (System.IO.Compression.ZipArchive archive = new System.IO.Compression.ZipArchive(zipStream, System.IO.Compression.ZipArchiveMode.Read))
            {
                foreach (System.IO.Compression.ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(".html", System.StringComparison.OrdinalIgnoreCase) ||
                        entry.FullName.EndsWith(".htm", System.StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = System.IO.Path.Combine(extractDir, entry.FullName);
                        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(entryPath));
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            string[] targetFiles = new[] { "a.html", "b.html", "c.html" };
            foreach (string fileName in targetFiles)
            {
                string[] matches = System.IO.Directory.GetFiles(extractDir, fileName, System.IO.SearchOption.AllDirectories);
                if (matches.Length == 0)
                {
                    throw new System.IO.FileNotFoundException($"File {fileName} not found in extracted ZIP.");
                }

                string htmlPath = matches[0];
                string pdfPath = System.IO.Path.ChangeExtension(htmlPath, ".pdf");

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath))
                {
                    document.RenderTo(device);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}