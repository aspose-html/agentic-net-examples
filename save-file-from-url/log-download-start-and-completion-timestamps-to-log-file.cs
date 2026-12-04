// Log download start and completion timestamps to a log file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

public sealed class NetworkLogger : MessageHandler
{
    private readonly string _logFilePath;
    public NetworkLogger(string logFilePath)
    {
        _logFilePath = logFilePath;
    }

    public override void Invoke(INetworkOperationContext context)
    {
        using (var writer = new StreamWriter(_logFilePath, true))
        {
            writer.WriteLine("Download start: " + DateTime.Now.ToString("o"));
            writer.WriteLine("Request URI: " + context.Request.RequestUri);
            writer.WriteLine("Request Headers: " + context.Request.Headers);
        }

        // Proceed with the request
        base.Next(context);

        using (var writer = new StreamWriter(_logFilePath, true))
        {
            writer.WriteLine("Response Status: " + context.Response.StatusCode);
            writer.WriteLine("Response Headers: " + context.Response.Headers);
            writer.WriteLine("Download completed: " + DateTime.Now.ToString("o"));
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
            string logPath = "download.log";
            var configuration = new Configuration();
            var networkService = configuration.GetService<INetworkService>();
            networkService.MessageHandlers.Add(new NetworkLogger(logPath));

            string url = "https://example.com";
            var document = new HTMLDocument(url);
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}