// Add retry logic for transient network failures when downloading images or icons.

using System;

public sealed class RetryMessageHandler : Aspose.Html.Net.MessageHandler
{
    private readonly int _maxRetries;
    public RetryMessageHandler(int maxRetries)
    {
        _maxRetries = maxRetries;
    }

    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        for (int attempt = 0; attempt <= _maxRetries; attempt++)
        {
            Next(context);
            if ((int)context.Response.StatusCode < 500)
                break;
        }
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration and add retry handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new RetryMessageHandler(3));

            // Load HTML document from a URL
            string url = "https://example.com";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                // Set image conversion options
                Aspose.Html.Saving.ImageSaveOptions saveOptions = new Aspose.Html.Saving.ImageSaveOptions();
                saveOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;

                // Convert HTML to PNG image
                string outputPath = "output.png";
                Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, outputPath);
                Console.WriteLine($"Conversion succeeded. Image saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}