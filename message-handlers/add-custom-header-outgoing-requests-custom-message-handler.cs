// Add a custom header to outgoing requests using a custom message handler.

using System;

public class CustomHeaderHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Headers["X-Custom-Header"] = "MyValue";
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration
            var configuration = new Aspose.Html.Configuration();

            // Get network service and add custom handler
            var network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new CustomHeaderHandler());

            // Load HTML document from a URL using the configuration with the custom header
            var document = new Aspose.Html.HTMLDocument("https://example.com", configuration);

            // Set PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, "output.pdf");

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}