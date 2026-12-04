// Throttle network requests to avoid overwhelming the target server during large‑scale website conversion.

using System;
using System.Text.RegularExpressions;
using System.Threading;

class ThrottleHandler : Aspose.Html.Net.MessageHandler
{
    private readonly TimeSpan _delay = TimeSpan.FromMilliseconds(500);

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Thread.Sleep(_delay);
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and add throttling handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new ThrottleHandler());

            // Prepare request to a sample URL
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");

            // Load the document with the custom configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                // Set save options (MHTML in this example)
                Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();
                string outputPath = "output.mhtml";

                // Convert and save
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                Console.WriteLine("Conversion completed: " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}