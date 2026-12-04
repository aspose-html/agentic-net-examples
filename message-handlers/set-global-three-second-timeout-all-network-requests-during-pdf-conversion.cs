// Set a global three‑second timeout for all network requests during PDF conversion.

public sealed class TimeoutMessageHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        context.Request.Timeout = System.TimeSpan.FromSeconds(3);
        Next(context);
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration and set global network timeout handler
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Insert(0, new TimeoutMessageHandler());

            // Prepare sample HTML file
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello, Aspose.HTML!</h1><img src=\"https://example.com/image.png\" alt=\"Sample Image\" /></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Define output PDF path
            string pdfPath = "output.pdf";

            // Set PDF save options
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF using the configuration with the timeout handler
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, configuration, pdfOptions, pdfPath);

            System.Console.WriteLine("PDF conversion completed successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error during PDF conversion: " + ex.Message);
        }
    }
}