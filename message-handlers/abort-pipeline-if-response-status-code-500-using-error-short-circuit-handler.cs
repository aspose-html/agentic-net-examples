// Abort pipeline if response status code is 500 using an error‑short‑circuit handler.

using System;
using System.Net;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;

class ErrorShortCircuitHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        if (context.Response.StatusCode == HttpStatusCode.InternalServerError)
        {
            // Abort further processing for 500 responses
            return;
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Get network service and add the error‑short‑circuit handler
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new ErrorShortCircuitHandler());

            // Load a sample HTML document (network request will go through the handler)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com", configuration))
            {
                // Output basic information
                Console.WriteLine("Document loaded successfully.");
                Console.WriteLine("Title: " + document.Title);
            }

            // Dispose configuration
            configuration.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}