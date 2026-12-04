// Enable JavaScript execution while loading the site to capture dynamic content in the HTML output.

using System;
using System.Threading;
using Aspose.Html;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";

            using (var resetEvent = new AutoResetEvent(false))
            {
                // Create configuration and set JavaScript timeout
                var config = Aspose.Html.Configuration.Create();
                var runtimeService = config.GetService<Aspose.Html.Services.IRuntimeService>();
                runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(30);

                using (var document = new Aspose.Html.HTMLDocument(config))
                {
                    string htmlResult = string.Empty;

                    document.OnReadyStateChange += (sender, e) =>
                    {
                        if (document.ReadyState == "complete")
                        {
                            htmlResult = document.DocumentElement != null
                                ? document.DocumentElement.TextContent
                                : string.Empty;
                            resetEvent.Set();
                        }
                    };

                    document.Navigate(url);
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