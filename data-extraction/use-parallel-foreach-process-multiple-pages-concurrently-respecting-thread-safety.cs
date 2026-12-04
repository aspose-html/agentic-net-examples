// Use Parallel.ForEach to process multiple pages concurrently while respecting thread safety.

using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Aspose.Html.Net;

abstract class baseHandler : Aspose.Html.Net.MessageHandler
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

class startHandler : baseHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        StartTimer(context.Request.RequestUri);
        Next(context);
    }
}

class stopHandler : baseHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        TimeSpan duration = StopTimer(context.Request.RequestUri);
        Console.WriteLine($"Request to {context.Request.RequestUri} took {duration.TotalMilliseconds} ms");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and attach network handlers
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new startHandler());
            network.MessageHandlers.Add(new stopHandler());

            // List of pages to process
            List<string> urls = new List<string>
            {
                "https://example.com",
                "https://example.org"
            };

            // Process pages concurrently
            Parallel.ForEach(urls, url =>
            {
                try
                {
                    // Load the page with the shared configuration
                    Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, configuration);

                    // Determine output file name
                    string host = new Uri(url).Host.Replace(".", "_");
                    string outputPath = Path.Combine(Directory.GetCurrentDirectory(), $"{host}.html");

                    // Save the document
                    document.Save(outputPath);
                    Console.WriteLine($"Saved {url} to {outputPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {url}: {ex.Message}");
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}