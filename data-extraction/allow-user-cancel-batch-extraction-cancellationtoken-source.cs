// Allow user to cancel batch extraction via a CancellationToken source.

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            // Sample URLs to process
            List<string> urls = new List<string>
            {
                "https://example.com",
                "https://example.org"
            };

            // Cancellation token source that cancels after 5 seconds (demo purpose)
            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(5));

            // Configuration for Aspose.HTML
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();

            foreach (string url in urls)
            {
                // Create an empty document and navigate asynchronously with cancellation support
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("about:blank", configuration);
                document.NavigateAsync(url, cts.Token).GetAwaiter().GetResult();

                // Convert the loaded document to PDF
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(),
                    $"output_{Guid.NewGuid()}.pdf");

                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
                Console.WriteLine($"Saved PDF: {outputPath}");
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Batch extraction was cancelled.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}