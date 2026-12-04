// Render html-with-css.html from the ZIP archive to outputs/css.pdf, preserving styling from sibling CSS files.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Paths (adjust as needed)
            string zipPath = "input.zip";
            string extractDirectory = "extracted";
            string fontsFolder = "fonts";
            string outputPdfPath = Path.Combine("outputs", "css.pdf");

            // Ensure directories exist
            System.IO.Directory.CreateDirectory(extractDirectory);
            System.IO.Directory.CreateDirectory(Path.GetDirectoryName(outputPdfPath));

            // Extract all entries (HTML, CSS, etc.) from the ZIP archive
            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string entryPath = Path.Combine(extractDirectory, entry.FullName);
                    string entryFolder = Path.GetDirectoryName(entryPath);
                    if (!string.IsNullOrEmpty(entryFolder))
                    {
                        System.IO.Directory.CreateDirectory(entryFolder);
                    }
                    entry.ExtractToFile(entryPath, true);
                }
            }

            // Locate the main HTML file
            string[] htmlFiles = System.IO.Directory.GetFiles(extractDirectory, "*.html", SearchOption.AllDirectories);
            if (htmlFiles.Length == 0)
            {
                htmlFiles = System.IO.Directory.GetFiles(extractDirectory, "*.htm", SearchOption.AllDirectories);
            }
            if (htmlFiles.Length == 0)
            {
                throw new FileNotFoundException("No HTML file found after ZIP extraction.");
            }

            // Configure Aspose.HTML
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.IUserAgentService userAgentService = configuration.GetService<Aspose.Html.Services.IUserAgentService>();
            userAgentService.FontsSettings.SetFontsLookupFolder(fontsFolder);

            // Load the HTML document (preserves linked CSS files)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFiles[0], configuration))
            using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdfPath))
            {
                document.RenderTo(device);
            }

            Console.WriteLine("PDF successfully created at: " + outputPdfPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}