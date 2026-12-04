// Log detailed extraction steps to a file using Serilog for troubleshooting purposes.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;
using Aspose.Html.Net;
using Aspose.Html.Services;

public sealed class TimeLoggerMessageHandler : Aspose.Html.Net.MessageHandler
{
    private readonly string logFileField;
    public TimeLoggerMessageHandler(string logFilePath)
    {
        logFileField = logFilePath;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        using (StreamWriter writer = new StreamWriter(logFileField, true))
        {
            writer.WriteLine("Request URI: " + context.Request.RequestUri);
            writer.WriteLine("Request Headers: " + Convert.ToString(context.Request.Headers));
            Next(context);
            writer.WriteLine("Response Status: " + context.Response.StatusCode);
            writer.WriteLine("Response Headers: " + Convert.ToString(context.Response.Headers));
            writer.WriteLine(new string('-', 40));
        }
    }
}

public class Program
{
    public static void Main()
    {
        string logPath = "extraction.log";
        try
        {
            File.AppendAllText(logPath, "=== Extraction started ===" + Environment.NewLine);

            // Create a minimal sample HTML file
            string htmlPath = "sample.html";
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Test Page</h1>
    <img src=""image1.png"" alt=""Image 1"" />
    <img src=""image2.jpg"" alt=""Image 2"" />
</body>
</html>";
            File.WriteAllText(htmlPath, htmlContent);
            File.AppendAllText(logPath, "Sample HTML file created at: " + Path.GetFullPath(htmlPath) + Environment.NewLine);

            // Configure network logging
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new TimeLoggerMessageHandler(logPath));

            // Load the HTML document with the configuration
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration);
            File.AppendAllText(logPath, "HTML document loaded: " + document.BaseURI + Environment.NewLine);

            // Evaluate XPath to select all <img> elements
            Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
                "//img",
                document,
                document.CreateNSResolver(document),
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);
            File.AppendAllText(logPath, "XPath evaluation completed." + Environment.NewLine);

            // Iterate over the result and log each image source
            Aspose.Html.Dom.Node node;
            while ((node = result.IterateNext()) != null)
            {
                Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)node;
                File.AppendAllText(logPath, "Image src: " + img.Src + Environment.NewLine);
            }

            File.AppendAllText(logPath, "=== Extraction finished ===" + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            File.AppendAllText(logPath, "Exception: " + ex.ToString() + Environment.NewLine);
        }
    }
}