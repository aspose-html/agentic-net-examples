// Add a custom message handler to log network errors during HTML loading, then output logs to console.

using System;
using System.Collections.Generic;
using System.Net;

public sealed class LogMessageHandler : Aspose.Html.Net.MessageHandler
{
    private readonly System.Collections.Generic.List<string> _messages = new System.Collections.Generic.List<string>();
    public System.Collections.Generic.IReadOnlyList<string> Messages => _messages.AsReadOnly();

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        if (context.Response.StatusCode != HttpStatusCode.OK)
        {
            _messages.Add(string.Format("Network error: {0} returned {1}", context.Request.RequestUri, context.Response.StatusCode));
        }
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            using (var configuration = new Aspose.Html.Configuration())
            {
                var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
                var handler = new LogMessageHandler();
                networkService.MessageHandlers.Add(handler);

                using (var document = new Aspose.Html.HTMLDocument("https://example.com", configuration))
                {
                    // Document loaded; no further processing needed for this example.
                }

                foreach (var message in handler.Messages)
                {
                    Console.WriteLine(message);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}