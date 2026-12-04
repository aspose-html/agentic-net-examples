// Configure user agent string, request a web page, and capture the final rendered HTML source.

using System;
using System.Threading;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";

            // Create request and set custom User-Agent
            var request = new Aspose.Html.Net.RequestMessage(url);
            request.Headers["User-Agent"] = "MyCustomAgent/1.0";

            // Load the page with the request
            using (var document = new Aspose.Html.HTMLDocument(request))
            {
                using (var resetEvent = new System.Threading.AutoResetEvent(false))
                {
                    string htmlResult = string.Empty;

                    document.OnReadyStateChange += (sender, e) =>
                    {
                        if (document.ReadyState == "complete")
                        {
                            htmlResult = document.DocumentElement != null
                                ? ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML
                                : string.Empty;
                            resetEvent.Set();
                        }
                    };

                    // Start navigation
                    document.Navigate(request);

                    // Wait for the document to finish loading/rendering
                    resetEvent.WaitOne();

                    Console.WriteLine(htmlResult);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}