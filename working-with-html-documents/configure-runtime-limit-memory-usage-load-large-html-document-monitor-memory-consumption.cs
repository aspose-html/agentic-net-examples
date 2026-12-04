// Configure runtime to limit memory usage, load a large HTML document, and monitor memory consumption.

using System;
using System.Diagnostics;
using System.Text;
using Aspose.Html;
using Aspose.Html.Services;

class Program
{
    static void Main()
    {
        try
        {
            // Configure runtime: limit JavaScript execution time (as a proxy for resource usage)
            var config = new Aspose.Html.Configuration();
            Aspose.Html.Services.IRuntimeService runtimeService = config.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(5);

            // Monitor memory before loading
            Process proc = Process.GetCurrentProcess();
            long memoryBefore = proc.WorkingSet64;
            Console.WriteLine($"Memory before loading: {memoryBefore / 1024 / 1024} MB");

            // Create a large HTML document (1 million 'a' characters)
            string largeHtml = new string('a', 1_000_000);
            var document = new Aspose.Html.HTMLDocument(largeHtml, "about:blank");

            // Note: HTMLDocument does not have a Render method; loading the content is sufficient for this example.

            // Monitor memory after loading
            long memoryAfter = proc.WorkingSet64;
            Console.WriteLine($"Memory after loading: {memoryAfter / 1024 / 1024} MB");
            Console.WriteLine($"Memory increase: {(memoryAfter - memoryBefore) / 1024 / 1024} MB");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}