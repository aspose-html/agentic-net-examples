// Measure total pipeline processing time and output to console using a timing handler.

using System;
using System.Diagnostics;
using Aspose.Html;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

public sealed class TimingHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        var requestTimer = System.Diagnostics.Stopwatch.StartNew();
        Next(context);
        requestTimer.Stop();
        System.Console.WriteLine("Request: " + context.Request.RequestUri + " | " + requestTimer.ElapsedMilliseconds + " ms");
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Create configuration and add the timing handler
            var configuration = new Aspose.Html.Configuration();
            var networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
            networkService.MessageHandlers.Add(new TimingHandler());

            // Measure total pipeline processing time
            var totalTimer = System.Diagnostics.Stopwatch.StartNew();

            // Load a sample HTML page
            var document = new Aspose.Html.HTMLDocument("https://example.com", configuration);

            // Convert to PDF
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, "output.pdf");

            totalTimer.Stop();
            System.Console.WriteLine("Total pipeline processing time: " + totalTimer.ElapsedMilliseconds + " ms");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}