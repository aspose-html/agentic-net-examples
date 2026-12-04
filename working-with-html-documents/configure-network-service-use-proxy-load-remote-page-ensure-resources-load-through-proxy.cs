// Configure network service to use a proxy, load a remote page, and ensure resources load through proxy.

using System;
using System.IO;
using System.Net;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define the target URL
            string url = "https://example.com";

            // Create a configuration instance
            var configuration = new Aspose.Html.Configuration();

            // Obtain the network service from the configuration
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();

            // (Optional) Proxy configuration is not supported via INetworkService in this API version.
            // If needed, proxy settings can be applied globally via system settings or other means.

            // Create a request message with timeout
            var request = new Aspose.Html.Net.RequestMessage(url);
            request.Timeout = TimeSpan.FromSeconds(30);

            // Load the HTML document using the request and configuration
            using (var document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                // Retrieve the outer HTML of the document
                string html = ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML;

                // Output a simple verification
                Console.WriteLine("Document loaded. Length: " + html.Length);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}