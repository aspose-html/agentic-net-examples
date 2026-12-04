// Exclude specific URL patterns from conversion using regular‑expression filters during processing.

using System;
using System.Text.RegularExpressions;
using Aspose.Html.Net;

class ExcludeUrlHandler : Aspose.Html.Net.MessageHandler
{
    private readonly Regex _excludeRegex = new Regex(".*ads.*", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        string url = context.Request.RequestUri.ToString();
        if (_excludeRegex.IsMatch(url))
        {
            // Skip processing this request
            return;
        }
        Next(context);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and add the custom message handler
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new ExcludeUrlHandler());

            // Prepare request and load the document
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage("https://example.com");
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request, configuration))
            {
                // Convert to MHTML
                Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();
                string outputPath = "output.mhtml";
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                Console.WriteLine($"Conversion completed. Output saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}