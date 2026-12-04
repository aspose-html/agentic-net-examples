// Insert an authentication handler after logging to enforce security checks.

using System;
using System.Collections.Generic;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html.IO;

class authHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        if (string.IsNullOrEmpty(context.Request.Headers["Authorization"]))
        {
            context.Response.StatusCode = System.Net.HttpStatusCode.Unauthorized;
            return;
        }
        Next(context);
    }
}

class logHandler : Aspose.Html.Net.MessageHandler
{
    private readonly System.Collections.Generic.List<string> logsField = new System.Collections.Generic.List<string>();
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        logsField.Add("URL: " + context.Request.RequestUri + " | Status: " + context.Response.StatusCode);
    }
    public System.Collections.Generic.IReadOnlyList<string> Logs => logsField;
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare configuration and network service
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // Add logging handler
            logHandler logger = new logHandler();
            network.MessageHandlers.Add(logger);

            // Add authentication handler after logging
            network.MessageHandlers.Add(new authHandler());

            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, World!</h1></body></html>";
            string baseUri = "about:blank";

            // Load document with configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri, configuration))
            {
                string outputPath = "output.html";
                document.Save(outputPath);
            }

            // Output logs
            foreach (string entry in logger.Logs)
            {
                System.Console.WriteLine(entry);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}