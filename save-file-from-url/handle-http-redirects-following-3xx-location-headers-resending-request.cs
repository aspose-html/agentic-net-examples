// Handle HTTP redirects by following 3xx Location headers and resending the request.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html.Saving;

class RedirectHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // First request
        Next(context);

        int redirectCount = 0;
        const int maxRedirects = 3;

        while (redirectCount < maxRedirects)
        {
            // Get status code
            int statusCode = (int)context.Response.StatusCode;

            // Look for Location header
            string location = null;
            foreach (var headerItem in context.Response.Headers)
            {
                if (headerItem == null) continue;
                string headerStr = headerItem.ToString();
                if (headerStr.StartsWith("Location:", StringComparison.OrdinalIgnoreCase))
                {
                    location = headerStr.Substring("Location:".Length).Trim();
                    break;
                }
            }

            // If it's a redirect and we have a Location, follow it
            if (statusCode >= 300 && statusCode < 400 && !string.IsNullOrEmpty(location))
            {
                // Resolve relative URLs against the current request URI
                var newUrl = new Aspose.Html.Url(location, context.Request.RequestUri.Href);
                context.Request.RequestUri = newUrl;
                redirectCount++;

                // Resend the request
                Next(context);
            }
            else
            {
                break;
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
            // Create configuration and attach the redirect handler
            var configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new RedirectHandler());

            // URL that may issue redirects
            string url = "https://httpbin.org/redirect/2";

            // Load the document using the custom configuration
            using (var document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                // Save the final resolved page
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine($"Document saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}