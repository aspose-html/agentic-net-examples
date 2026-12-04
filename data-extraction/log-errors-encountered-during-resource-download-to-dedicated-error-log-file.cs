// Log errors encountered during resource download to a dedicated error log file.

using System;
using System.IO;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

public sealed class LogMessageHandler : Aspose.Html.Net.MessageHandler
{
    private readonly string _logFilePath;
    public LogMessageHandler(string logFilePath)
    {
        _logFilePath = logFilePath;
    }
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        using (StreamWriter writer = new StreamWriter(_logFilePath, true))
        {
            writer.WriteLine("Request URI: " + context.Request.RequestUri);
            writer.WriteLine("Request Headers: " + Convert.ToString(context.Request.Headers));
            Next(context);
            writer.WriteLine("Response Status: " + context.Response.StatusCode);
            writer.WriteLine("Response Headers: " + Convert.ToString(context.Response.Headers));
            if (context.Response.StatusCode != HttpStatusCode.OK)
            {
                writer.WriteLine("ERROR: Non-OK response for " + context.Request.RequestUri);
            }
            writer.WriteLine(new string('-', 40));
        }
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            string logPath = "resource_download_errors.log";
            string outputPath = "output.pdf";
            string url = "https://example.com";

            // Ensure log file directory exists
            string logDir = Path.GetDirectoryName(Path.GetFullPath(logPath));
            if (!string.IsNullOrEmpty(logDir))
            {
                Directory.CreateDirectory(logDir);
            }

            // Create configuration and attach logging handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Insert(0, new LogMessageHandler(logPath));

            // Load HTML document with the configuration (this will trigger resource downloads)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                // Render to PDF to ensure resources are processed
                using (Aspose.Html.Rendering.Pdf.PdfDevice device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
                {
                    document.RenderTo(device);
                }
            }

            Console.WriteLine("Conversion completed. Check the log file for any download errors.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}