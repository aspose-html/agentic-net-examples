// Configure sandbox to limit JavaScript memory usage, load a script‑intensive page, and monitor resource consumption.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create configuration and enable script sandboxing
            var config = new Aspose.Html.Configuration();
            config.Security |= Aspose.Html.Sandbox.Scripts;

            // Optional: limit JavaScript execution time
            var runtime = config.GetService<Aspose.Html.Services.IRuntimeService>();
            if (runtime != null)
            {
                runtime.JavaScriptTimeout = TimeSpan.FromSeconds(5);
            }

            // Sample HTML with intensive scripts
            string html = "<!DOCTYPE html><html><head>" +
                          "<script>for(let i=0;i<1000000;i++){};</script>" +
                          "<script>for(let i=0;i<1000000;i++){};</script>" +
                          "</head><body><h1>Script‑Intensive Test</h1></body></html>";

            // Measure memory before loading
            long memoryBefore = GC.GetTotalMemory(true);

            // Load the document with sandbox configuration
            using (var document = new Aspose.Html.HTMLDocument(html, "about:blank", config))
            {
                string text = document.DocumentElement != null ? document.DocumentElement.TextContent : string.Empty;
                Console.WriteLine(text);
            }

            // Measure memory after loading
            long memoryAfter = GC.GetTotalMemory(true);
            Console.WriteLine($"Memory used: {memoryAfter - memoryBefore} bytes");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}