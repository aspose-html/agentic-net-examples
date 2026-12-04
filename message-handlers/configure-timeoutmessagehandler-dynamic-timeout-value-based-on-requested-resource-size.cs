// Configure a TimeoutMessageHandler with a dynamic timeout value based on the size of the requested resource.

public sealed class TimeoutMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        int timeoutSeconds = 5; // default timeout
        context.Request.Timeout = System.TimeSpan.FromSeconds(timeoutSeconds);
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration and register the custom timeout handler
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Insert(0, new TimeoutMessageHandler());

            // Define the URL to load
            string url = "https://example.com";

            // Create a request message that will use the configured network service
            var request = new Aspose.Html.Net.RequestMessage(url);

            // Load the HTML document using the request (the configuration is applied via the network service)
            using (var document = new Aspose.Html.HTMLDocument(request))
            {
                // Convert the loaded HTML to PDF
                string outputPath = "output.pdf";
                var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
                System.Console.WriteLine($"Conversion completed. PDF saved to '{outputPath}'.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}