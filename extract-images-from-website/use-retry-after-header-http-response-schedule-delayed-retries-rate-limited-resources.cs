// Use a retry‑after header from HTTP response to schedule delayed retries for rate‑limited resources.

using System;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class RetryAfterMessageHandler : Aspose.Html.Net.MessageHandler
{
    private readonly int _maxRetries;
    public RetryAfterMessageHandler(int maxRetries)
    {
        _maxRetries = maxRetries;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        for (int attempt = 0; attempt <= _maxRetries; attempt++)
        {
            // Send the request (or re-send on retry)
            Next(context);

            int status = (int)context.Response.StatusCode;

            // Success (non‑retryable) status codes
            if (status != 429 && status < 500)
                break;

            // Try to honor the Retry‑After header
            string retryAfter = context.Response.Headers["Retry-After"];
            if (!string.IsNullOrEmpty(retryAfter))
            {
                // Retry‑After can be seconds or an HTTP‑date
                if (int.TryParse(retryAfter, out int seconds))
                {
                    Thread.Sleep(TimeSpan.FromSeconds(seconds));
                }
                else if (DateTime.TryParse(retryAfter, out DateTime retryDate))
                {
                    TimeSpan delay = retryDate.ToUniversalTime() - DateTime.UtcNow;
                    if (delay > TimeSpan.Zero)
                        Thread.Sleep(delay);
                }
                else
                {
                    // Unrecognised format – fallback to a short wait
                    Thread.Sleep(TimeSpan.FromSeconds(1));
                }
            }
            else
            {
                // No header – use a default back‑off
                Thread.Sleep(TimeSpan.FromSeconds(1));
            }
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Configure Aspose.HTML and add the custom handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new RetryAfterMessageHandler(3));

            // Prepare a request (replace with an actual rate‑limited URL if needed)
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");
            request.Timeout = TimeSpan.FromSeconds(30);

            // Load the document using the request and the custom configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                string html = document.DocumentElement != null ? document.DocumentElement.OuterHTML : string.Empty;
                Console.WriteLine(html);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}