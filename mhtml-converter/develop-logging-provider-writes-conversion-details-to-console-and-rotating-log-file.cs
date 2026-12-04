// Develop a logging provider that writes conversion details to both console and a rotating log file.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a minimal HTML file
            string inputPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello Aspose</h1></body></html>";
            System.IO.File.WriteAllText(inputPath, htmlContent);

            // Define output PDF path and log file path
            string outputPath = "output.pdf";
            string logPath = "conversion.log";

            // Configure Aspose.HTML and add the logging handler
            var configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new RotatingLogHandler(logPath));

            // Perform HTML to PDF conversion
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, new Aspose.Html.Saving.PdfSaveOptions(), outputPath);

            Console.WriteLine("Conversion completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Logging provider that writes to console and a rotating log file
public sealed class RotatingLogHandler : Aspose.Html.Net.MessageHandler
{
    private readonly string _logFilePath;
    private const long MaxFileSize = 1024 * 1024; // 1 MB

    public RotatingLogHandler(string logFilePath)
    {
        _logFilePath = logFilePath;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        RotateIfNeeded();

        using (var writer = new System.IO.StreamWriter(_logFilePath, true))
        {
            string requestInfo = "Request URI: " + context.Request.RequestUri;
            string requestHeaders = "Request Headers: " + System.Convert.ToString(context.Request.Headers);
            Console.WriteLine(requestInfo);
            Console.WriteLine(requestHeaders);
            writer.WriteLine(requestInfo);
            writer.WriteLine(requestHeaders);

            // Continue the pipeline
            Next(context);

            string responseInfo = "Response Status: " + context.Response.StatusCode;
            string responseHeaders = "Response Headers: " + System.Convert.ToString(context.Response.Headers);
            Console.WriteLine(responseInfo);
            Console.WriteLine(responseHeaders);
            writer.WriteLine(responseInfo);
            writer.WriteLine(responseHeaders);
            writer.WriteLine(new string('-', 40));
        }
    }

    private void RotateIfNeeded()
    {
        try
        {
            if (System.IO.File.Exists(_logFilePath))
            {
                var fileInfo = new System.IO.FileInfo(_logFilePath);
                if (fileInfo.Length > MaxFileSize)
                {
                    string archivePath = _logFilePath + ".1";
                    System.IO.File.Move(_logFilePath, archivePath);
                }
            }
        }
        catch
        {
            // Ignore rotation errors
        }
    }
}