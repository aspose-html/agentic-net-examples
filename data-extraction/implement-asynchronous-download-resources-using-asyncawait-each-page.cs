// Implement asynchronous download of resources using async/await for each page.

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task<string> DownloadPageAsync(string url)
    {
        using (var document = new Aspose.Html.HTMLDocument())
        {
            await document.NavigateAsync(url, System.Threading.CancellationToken.None);
            var html = ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML;
            return html;
        }
    }

    static async Task Main(string[] args)
    {
        try
        {
            string[] urls = new string[]
            {
                "https://example.com",
                "https://example.org"
            };

            var downloadTasks = urls.Select(u => DownloadPageAsync(u)).ToArray();
            string[] results = await Task.WhenAll(downloadTasks);

            for (int i = 0; i < urls.Length; i++)
            {
                Console.WriteLine($"Content from {urls[i]}:");
                Console.WriteLine(results[i]);
                Console.WriteLine(new string('-', 80));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}