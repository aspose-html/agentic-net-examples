// Detect and log any parsing warnings such as unknown tags or attributes during load.

using System;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class LogMessageHandler : MessageHandler
{
    public override void Invoke(INetworkOperationContext context)
    {
        if (context.Response.StatusCode != HttpStatusCode.OK)
        {
            Console.WriteLine($"Network warning: {context.Request.RequestUri} returned status {context.Response.StatusCode}");
        }
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and attach a message handler to capture network warnings
            var configuration = new Configuration();
            var networkService = configuration.GetService<INetworkService>();
            var handlers = networkService.MessageHandlers;
            handlers.Insert(0, new LogMessageHandler());

            // Sample HTML with an unknown tag and attribute
            string htmlContent = "<html><head><title>Sample</title></head><body><unknownTag unknownAttr='value'>Hello</unknownTag></body></html>";

            // Load HTML content using the configuration
            var document = new HTMLDocument(htmlContent, "about:blank", configuration);

            // Simple processing: list all element tag names
            var elements = document.GetElementsByTagName("*");
            for (int i = 0; i < elements.Length; i++)
            {
                var element = (Aspose.Html.Dom.Element)elements[i];
                Console.WriteLine($"Tag: {element.TagName}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}