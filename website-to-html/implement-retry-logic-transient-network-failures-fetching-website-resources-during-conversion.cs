// Implement retry logic for transient network failures when fetching website resources during conversion.

using System;
using System.IO;
using System.Threading;
using Aspose.Html.Net;
using Aspose.Html.Services;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html;

class RetryMessageHandler : Aspose.Html.Net.MessageHandler
{
    private readonly int _maxRetries;
    public RetryMessageHandler(int maxRetries)
    {
        _maxRetries = maxRetries;
    }
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        for (int i = 0; i <= _maxRetries; i++)
        {
            Next(context);
            if ((int)context.Response.StatusCode < 500)
                break;
        }
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and add retry handler for network operations
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
            network.MessageHandlers.Add(new RetryMessageHandler(3));

            // Load HTML document from a URL with the configured retry logic
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com", configuration))
            {
                // Convert HTML to PDF
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, "output.pdf");
                Console.WriteLine("HTML successfully converted to PDF: output.pdf");
            }

            // Example of MHTML to PDF conversion with retry on I/O errors
            ConvertMhtmlToPdfWithRetry("sample.mhtml", "mhtml_output.pdf", 3);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ConvertMhtmlToPdfWithRetry(string inputPath, string outputPath, int maxAttempts)
    {
        Exception lastException = null;
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
                {
                    Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }
                Console.WriteLine($"MHTML successfully converted to PDF on attempt {attempt}: {outputPath}");
                return;
            }
            catch (System.IO.IOException ioEx)
            {
                lastException = ioEx;
                Thread.Sleep(1000);
            }
            catch (System.UnauthorizedAccessException uaEx)
            {
                lastException = uaEx;
                Thread.Sleep(1000);
            }
        }
        throw lastException;
    }
}