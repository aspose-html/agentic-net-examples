// Log request processing start and end timestamps with a timestamping handler.

using System;
using System.Diagnostics;
using System.Collections.Concurrent;

abstract class RequestDurationLoggingMessageHandler : Aspose.Html.Net.MessageHandler
{
    protected static readonly ConcurrentDictionary<Aspose.Html.Url, Stopwatch> timers = new ConcurrentDictionary<Aspose.Html.Url, Stopwatch>();

    protected void StartTimer(Aspose.Html.Url url)
    {
        timers[url] = Stopwatch.StartNew();
    }

    protected TimeSpan StopTimer(Aspose.Html.Url url)
    {
        if (timers.TryRemove(url, out Stopwatch sw))
        {
            sw.Stop();
            return sw.Elapsed;
        }
        return TimeSpan.Zero;
    }
}

class StartRequestDurationLoggingMessageHandler : RequestDurationLoggingMessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        StartTimer(context.Request.RequestUri);
        Debug.WriteLine($"Start: {DateTime.UtcNow:o}, resource: {context.Request.RequestUri.Pathname}");
        Next(context);
    }
}

class StopRequestDurationLoggingMessageHandler : RequestDurationLoggingMessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        TimeSpan duration = StopTimer(context.Request.RequestUri);
        Debug.WriteLine($"End: {DateTime.UtcNow:o}, elapsed: {duration:g}, resource: {context.Request.RequestUri.Pathname}");
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new StartRequestDurationLoggingMessageHandler());
            networkService.MessageHandlers.Add(new StopRequestDurationLoggingMessageHandler());

            // Load a sample HTML document; the network handlers will log timestamps.
            var document = new Aspose.Html.HTMLDocument("https://example.com", configuration);
            // Optionally, access a property to ensure the document is fully loaded.
            Debug.WriteLine($"Document title: {document.Title}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}