// Add StartRequestDurationLoggingMessageHandler and StopRequestDurationLoggingMessageHandler to capture HTTP request execution times.

using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace AsposeHtmlRequestLoggingExample
{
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
            Next(context);
        }
    }

    class StopRequestDurationLoggingMessageHandler : RequestDurationLoggingMessageHandler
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
        static void Main()
        {
            try
            {
                var configuration = new Aspose.Html.Configuration();
                var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
                networkService.MessageHandlers.Add(new StartRequestDurationLoggingMessageHandler());
                networkService.MessageHandlers.Add(new StopRequestDurationLoggingMessageHandler());

                string url = "https://example.com";
                using (var document = new Aspose.Html.HTMLDocument(url, configuration))
                {
                    string outputPath = "output.html";
                    document.Save(outputPath);
                    Console.WriteLine("Document saved to " + outputPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}