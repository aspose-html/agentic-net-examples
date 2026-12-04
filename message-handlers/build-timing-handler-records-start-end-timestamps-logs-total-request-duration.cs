// Build a timing handler that records start and end timestamps and logs total request duration.

using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using Aspose.Html;
using Aspose.Html.Net;

namespace TimingHandlerExample
{
    // Abstract base handler for request duration logging
    public abstract class RequestDurationLoggingMessageHandler : Aspose.Html.Net.MessageHandler
    {
        private static readonly ConcurrentDictionary<Aspose.Html.Url, Stopwatch> _timers = new ConcurrentDictionary<Aspose.Html.Url, Stopwatch>();

        protected void StartTimer(Aspose.Html.Url url)
        {
            var stopwatch = Stopwatch.StartNew();
            _timers[url] = stopwatch;
        }

        protected TimeSpan StopTimer(Aspose.Html.Url url)
        {
            if (_timers.TryRemove(url, out var stopwatch))
            {
                stopwatch.Stop();
                return stopwatch.Elapsed;
            }
            return TimeSpan.Zero;
        }
    }

    // Handler that starts the timer before the request is sent
    public class StartRequestDurationLoggingMessageHandler : RequestDurationLoggingMessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            StartTimer(context.Request.RequestUri);
            Next(context);
        }
    }

    // Handler that stops the timer after the request completes and logs the duration
    public class StopRequestDurationLoggingMessageHandler : RequestDurationLoggingMessageHandler
    {
        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            TimeSpan duration = StopTimer(context.Request.RequestUri);
            Debug.WriteLine($"Elapsed: {duration:g}, resource: {context.Request.RequestUri.Pathname}");
            Next(context);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Create configuration and register the timing handlers
                var configuration = new Aspose.Html.Configuration();
                var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
                networkService.MessageHandlers.Add(new StartRequestDurationLoggingMessageHandler());
                networkService.MessageHandlers.Add(new StopRequestDurationLoggingMessageHandler());

                // Load a sample HTML document using the configured network service
                var document = new Aspose.Html.HTMLDocument("https://example.com", configuration);

                // Optionally, save the document to verify loading succeeded
                document.Save("output.html");
                Console.WriteLine("Document loaded and saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}