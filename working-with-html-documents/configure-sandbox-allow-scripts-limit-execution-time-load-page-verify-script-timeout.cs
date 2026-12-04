// Configure sandbox to allow scripts but limit execution time, load a page, and verify script timeout.

using System;
using Aspose.Html;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and enable script execution
            var configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Set JavaScript execution timeout (e.g., 1 second)
            var runtime = configuration.GetService<IRuntimeService>();
            if (runtime != null)
            {
                runtime.JavaScriptTimeout = TimeSpan.FromSeconds(1);
            }

            // Sample HTML with an infinite loop script
            string html = "<html><body><script>while(true) {}</script><div id='content'>Hello, world!</div></body></html>";

            // Load the HTML document with the configuration
            using (var document = new Aspose.Html.HTMLDocument(html, "about:blank", configuration))
            {
                // Attempt to read text content; script timeout should trigger an exception
                string text = document.DocumentElement != null ? document.DocumentElement.TextContent : string.Empty;
                Console.WriteLine(text);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}