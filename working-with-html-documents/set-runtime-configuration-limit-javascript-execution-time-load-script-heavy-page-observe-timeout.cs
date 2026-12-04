// Set runtime configuration to limit JavaScript execution time, load a script‑heavy page, and observe timeout.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and enable script execution
            var configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Set JavaScript execution timeout
            var runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            if (runtimeService != null)
            {
                runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(2);
            }

            // Load a script‑heavy page
            string url = "https://example.com"; // replace with a script‑heavy URL if desired
            using (var document = new Aspose.Html.HTMLDocument(url, configuration))
            {
                string text = document.DocumentElement != null ? document.DocumentElement.TextContent : string.Empty;
                Console.WriteLine(text);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}