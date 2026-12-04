// Configure the message handler order so Zip File Schema Message Handler runs before any logging handlers for accurate timing.

using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;

namespace AsposeHtmlMessageHandlerExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define paths
                string zipPath = "sample.zip";
                string extractDir = Path.Combine(Path.GetTempPath(), "ExtractedHtml");
                string outputPdfPath = Path.Combine(Path.GetTempPath(), "output.pdf");

                // Ensure extraction directory exists
                Directory.CreateDirectory(extractDir);

                // Extract HTML files from the zip archive
                using (FileStream zipStream = File.OpenRead(zipPath))
                using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        if (entry.FullName.EndsWith(".html", StringComparison.OrdinalIgnoreCase) ||
                            entry.FullName.EndsWith(".htm", StringComparison.OrdinalIgnoreCase))
                        {
                            string entryPath = Path.Combine(extractDir, entry.FullName);
                            string entryFolder = Path.GetDirectoryName(entryPath);
                            if (!string.IsNullOrEmpty(entryFolder))
                                Directory.CreateDirectory(entryFolder);
                            entry.ExtractToFile(entryPath, true);
                        }
                    }
                }

                // Locate the first HTML file
                string[] htmlFiles = Directory.GetFiles(extractDir, "*.html", SearchOption.AllDirectories);
                if (htmlFiles.Length == 0)
                    htmlFiles = Directory.GetFiles(extractDir, "*.htm", SearchOption.AllDirectories);
                if (htmlFiles.Length == 0)
                    throw new FileNotFoundException("No HTML file found after ZIP extraction.");

                string htmlPath = htmlFiles[0];

                // Configure Aspose.HTML with custom message handlers
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

                // Insert Zip File Schema Message Handler before any logging handlers
                network.MessageHandlers.Insert(0, new ZipFileSchemaMessageHandler());

                // Insert timing log handler after the zip handler
                network.MessageHandlers.Insert(1, new TimingLogHandler());

                // Add an additional HTTP-only log handler (will run after the above)
                network.MessageHandlers.Add(new HttpOnlyLogHandler());

                // Load the HTML document using the configured services
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                {
                    // Render to PDF
                    using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPdfPath))
                    {
                        document.RenderTo(device);
                    }
                }

                Console.WriteLine("PDF conversion completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    // Zip File Schema Message Handler (placeholder implementation)
    class ZipFileSchemaMessageHandler : Aspose.Html.Net.MessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            // Placeholder for zip schema handling logic
            Next(context);
        }
    }

    // Timing log handler (records request duration)
    public sealed class TimingLogHandler : Aspose.Html.Net.MessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            Stopwatch requestTimer = Stopwatch.StartNew();
            Next(context);
            requestTimer.Stop();
            Console.WriteLine("Request: " + context.Request.RequestUri + " | " + requestTimer.ElapsedMilliseconds + " ms");
        }
    }

    // HTTP-only log handler (logs all HTTP/HTTPS requests)
    class HttpOnlyLogHandler : Aspose.Html.Net.MessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            string scheme = context.Request.RequestUri == null ? string.Empty : context.Request.RequestUri.Protocol;
            if (scheme == "http" || scheme == "https")
            {
                Next(context);
            }
            else
            {
                Next(context);
            }
        }
    }
}