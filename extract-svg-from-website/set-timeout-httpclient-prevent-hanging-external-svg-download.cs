// Set a timeout on HttpClient to prevent hanging during external SVG download.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // URL of the external SVG resource
            string url = "https://example.com/sample.svg";

            // Create a request message with a timeout to avoid hanging
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);
            request.Timeout = System.TimeSpan.FromSeconds(10);

            // Load the SVG document using the request
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(request);

            // Save the loaded document to a local file
            string outputPath = Path.Combine(Path.GetTempPath(), "downloaded.svg");
            document.Save(outputPath);
            Console.WriteLine($"SVG downloaded and saved to: {outputPath}");

            // Clean up
            document.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}