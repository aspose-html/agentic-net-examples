// Use a cancellation token to allow the asynchronous download operation to be cancelled by the user.

using System;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Html;

class Program
{
    static async Task Main()
    {
        try
        {
            string url = "https://example.com";

            using var document = new Aspose.Html.HTMLDocument();

            using var cts = new CancellationTokenSource();
            // Cancel the operation after 3 seconds (demo purpose)
            cts.CancelAfter(TimeSpan.FromSeconds(3));

            await document.NavigateAsync(url, cts.Token);
            Console.WriteLine("Document loaded successfully.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Loading was cancelled.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}