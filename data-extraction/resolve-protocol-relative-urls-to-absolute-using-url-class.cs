// Resolve protocol‑relative URLs (starting with //) to absolute URLs using the Url class.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and obtain the network service
            var configuration = new Aspose.Html.Configuration();
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new ProtocolRelativeUrlHandler());

            // Sample HTML containing a protocol‑relative URL
            string htmlContent = "<html><body><img src='//example.com/image.png' alt='sample'></body></html>";

            // Write the HTML to a temporary file
            string tempHtmlPath = Path.Combine(Path.GetTempPath(), "sample.html");
            File.WriteAllText(tempHtmlPath, htmlContent);

            // Load the document using the configuration (triggers network requests)
            using (var document = new Aspose.Html.HTMLDocument(tempHtmlPath, configuration))
            {
                // Locate the <img> element
                var img = (Aspose.Html.HTMLImageElement)document.QuerySelector("img");

                // Output the original and resolved src attributes
                Console.WriteLine("Original src attribute: " + img.GetAttribute("src"));
                Console.WriteLine("Resolved src URL: " + img.Src);
            }

            // Clean up temporary file
            File.Delete(tempHtmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Message handler that resolves protocol‑relative URLs to absolute URLs
class ProtocolRelativeUrlHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        // If the URL lacks a protocol, prepend "https:"
        if (string.IsNullOrEmpty(context.Request.RequestUri.Protocol))
        {
            string absoluteUrl = "https:" + context.Request.RequestUri.Href;
            context.Request.RequestUri = new Aspose.Html.Url(absoluteUrl);
        }

        Next(context);
    }
}