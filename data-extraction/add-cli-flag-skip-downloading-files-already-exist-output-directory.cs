// Add a CLI flag to skip downloading files that already exist in the output directory.

using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;

public sealed class TimeoutHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = System.TimeSpan.FromSeconds(30);
        Next(context);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            // Default values
            string zipPath = "input.zip";
            string outputDir = "output";
            bool skipExisting = false;

            // Simple CLI parsing
            foreach (string arg in args)
            {
                if (arg.Equals("--skip-existing", StringComparison.OrdinalIgnoreCase) ||
                    arg.Equals("-s", StringComparison.OrdinalIgnoreCase))
                {
                    skipExisting = true;
                }
                else if (arg.StartsWith("--zip=", StringComparison.OrdinalIgnoreCase))
                {
                    zipPath = arg.Substring("--zip=".Length);
                }
                else if (arg.StartsWith("--out=", StringComparison.OrdinalIgnoreCase))
                {
                    outputDir = arg.Substring("--out=".Length);
                }
            }

            // Ensure output directory exists
            System.IO.Directory.CreateDirectory(outputDir);

            // Extract HTML files from the ZIP to a temporary folder
            string extractDir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "AsposeHtmlExtract_" + Guid.NewGuid().ToString("N"));
            System.IO.Directory.CreateDirectory(extractDir);

            using (FileStream zipStream = File.OpenRead(zipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    if (entry.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
                        entry.FullName.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                    {
                        string entryPath = System.IO.Path.Combine(extractDir, entry.FullName);
                        string entryFolder = System.IO.Path.GetDirectoryName(entryPath);
                        if (!string.IsNullOrEmpty(entryFolder))
                        {
                            System.IO.Directory.CreateDirectory(entryFolder);
                        }
                        entry.ExtractToFile(entryPath, true);
                    }
                }
            }

            // Find all HTML files
            string[] htmlFiles = System.IO.Directory.GetFiles(extractDir, "*.html", SearchOption.AllDirectories);
            if (htmlFiles.Length == 0)
            {
                htmlFiles = System.IO.Directory.GetFiles(extractDir, "*.htm", SearchOption.AllDirectories);
            }
            if (htmlFiles.Length == 0)
            {
                throw new FileNotFoundException("No HTML file found after ZIP extraction.");
            }

            // Process each HTML file
            foreach (string htmlPath in htmlFiles)
            {
                string fileNameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(htmlPath);
                string pdfPath = System.IO.Path.Combine(outputDir, fileNameWithoutExt + ".pdf");

                if (skipExisting && File.Exists(pdfPath))
                {
                    Console.WriteLine($"Skipping existing file: {pdfPath}");
                    continue;
                }

                // Configure Aspose.Html
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
                networkService.MessageHandlers.Insert(0, new TimeoutHandler());

                // Load HTML document
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(pdfPath))
                {
                    document.RenderTo(device);
                }

                Console.WriteLine($"Converted '{htmlPath}' to PDF at '{pdfPath}'.");
            }

            // Cleanup temporary extraction folder
            try
            {
                System.IO.Directory.Delete(extractDir, true);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}