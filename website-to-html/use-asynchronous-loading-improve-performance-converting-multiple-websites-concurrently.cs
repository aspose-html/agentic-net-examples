// Use asynchronous loading to improve performance when converting multiple websites concurrently.

using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        try
        {
            string[] urls = { "https://example.com", "https://example.org" };
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            var tasks = new Task[urls.Length];
            for (int i = 0; i < urls.Length; i++)
            {
                string url = urls[i];
                string fileName = new Uri(url).Host.Replace(".", "_") + ".pdf";
                string outputPath = Path.Combine(outputDir, fileName);
                tasks[i] = ConvertWebsiteToPdfAsync(url, outputPath);
            }

            await Task.WhenAll(tasks);
            Console.WriteLine("All conversions completed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static async Task ConvertWebsiteToPdfAsync(string url, string outputPath)
    {
        using (var document = new Aspose.Html.HTMLDocument())
        {
            await document.NavigateAsync(url, CancellationToken.None);

            using (var device = new Aspose.Html.Rendering.Pdf.PdfDevice(outputPath))
            {
                var renderer = new Aspose.Html.Rendering.HtmlRenderer();
                renderer.Render(device, document);
            }
        }
    }
}