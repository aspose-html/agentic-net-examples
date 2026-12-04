// Replace a local HTMLDocument with supplied local markup through NavigateAsync using a local base URI and await completion before saving HTML.

using System;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Sample HTML markup to load
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Local base URI (adjust as needed)
            string baseUri = "file:///C:/temp/";

            // Create an empty HTMLDocument
            var document = new Aspose.Html.HTMLDocument();

            // Navigate asynchronously with the markup and base URI
            await document.NavigateAsync(htmlContent, baseUri, CancellationToken.None);

            // Save the resulting document to a file
            string outputPath = "result.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}