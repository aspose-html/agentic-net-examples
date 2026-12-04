// Configure network timeout values in a Configuration object and apply to all message handlers.

using System;

public sealed class TimeoutHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = System.TimeSpan.FromSeconds(5);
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
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            // Get network service and add the timeout handler
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new TimeoutHandler());

            // Convert a web page to PDF using the configured timeout handler
            string sourceUrl = "https://example.com";
            string outputPath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(sourceUrl, configuration, new Aspose.Html.Saving.PdfSaveOptions(), outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}