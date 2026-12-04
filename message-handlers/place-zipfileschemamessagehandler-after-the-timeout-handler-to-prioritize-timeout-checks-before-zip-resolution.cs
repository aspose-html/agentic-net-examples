// Place ZipFileSchemaMessageHandler after the timeout handler to prioritize timeout checks before ZIP resolution.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare paths
            string zipPath = "sample.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "ExtractedHtml");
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
            string outputPath = Path.Combine(Path.GetTempPath(), "output.pdf");

            // Configure Aspose.Html
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Add custom network handlers
            network.MessageHandlers.Insert(0, new LogHandler());
            network.MessageHandlers.Add(new TimeoutHandler(30));
            network.MessageHandlers.Add(new ProtocolHandler("custom"));

            // Load the HTML document with the configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                // Render to PDF
                using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
                {
                    document.RenderTo(device);
                }
            }

            Console.WriteLine($"PDF successfully created at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Timeout handler that sets request timeout (seconds)
class TimeoutHandler : Aspose.Html.Net.MessageHandler
{
    private readonly int _seconds;
    public TimeoutHandler(int seconds) => _seconds = seconds;

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = TimeSpan.FromSeconds(_seconds);
        Next(context);
    }
}

// Logging handler that writes request URI and response status code
class LogHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        Console.WriteLine($"{context.Request.RequestUri} | {context.Response.StatusCode}");
    }
}

// Protocol handler that filters a specific protocol
class ProtocolHandler : Aspose.Html.Net.MessageHandler
{
    public ProtocolHandler()
    {
        // Default constructor – no filter added
    }

    public ProtocolHandler(string protocol)
    {
        Filters.Add(new Aspose.Html.Net.MessageFilters.ProtocolMessageFilter(protocol));
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
    }
}

// Sealed handler example (same as TimeoutHandler but sealed)
public sealed class CustomTimeoutHandler : Aspose.Html.Net.MessageHandler
{
    private readonly int _seconds;
    public CustomTimeoutHandler(int seconds) => _seconds = seconds;

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = TimeSpan.FromSeconds(_seconds);
        Next(context);
    }
}