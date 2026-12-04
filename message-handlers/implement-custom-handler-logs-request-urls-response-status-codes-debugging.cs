// Implement a custom handler that logs request URLs and response status codes for debugging.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

public sealed class LoggingHandler : Aspose.Html.Net.MessageHandler
{
    private readonly List<string> _messages = new List<string>();
    public IReadOnlyList<string> Messages => _messages.AsReadOnly();

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        _messages.Add("Request " + context.Request.RequestUri + " returned status " + context.Response.StatusCode);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration and attach custom network handler
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            var handler = new LoggingHandler();
            networkService.MessageHandlers.Add(handler);

            // Load a sample HTML document using the configuration with the handler attached
            using (var document = new Aspose.Html.HTMLDocument("https://example.com", configuration))
            {
                // Document is loaded; you can perform additional operations here if needed
                Console.WriteLine("Document title: " + document.Title);
            }

            // Output logged request/response information
            foreach (var message in handler.Messages)
            {
                Console.WriteLine(message);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}