// Provide a progress callback delegate to report percentage completed during download.

using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            string outputPdfPath = "output.pdf";

            // Define progress callback
            Action<int> progressCallback = percent =>
                Console.WriteLine($"Download progress: {percent}%");

            // Download HTML content with progress reporting
            string htmlContent = DownloadWithProgressAsync(url, progressCallback).GetAwaiter().GetResult();

            // Load HTML content into a document (use two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert HTML to PDF
            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            Console.WriteLine($"Conversion completed. PDF saved to: {outputPdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static async Task<string> DownloadWithProgressAsync(string requestUri, Action<int> progress)
    {
        using (var httpClient = new HttpClient())
        using (var response = await httpClient.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead))
        {
            response.EnsureSuccessStatusCode();

            var contentLength = response.Content.Headers.ContentLength;
            using (var stream = await response.Content.ReadAsStreamAsync())
            using (var memoryStream = new MemoryStream())
            {
                var buffer = new byte[8192];
                long totalRead = 0;
                int read;
                while ((read = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    await memoryStream.WriteAsync(buffer, 0, read);
                    totalRead += read;
                    if (contentLength.HasValue)
                    {
                        int percent = (int)((totalRead * 100L) / contentLength.Value);
                        progress(percent);
                    }
                }

                // Ensure 100% progress if content length was known
                if (contentLength.HasValue)
                    progress(100);

                memoryStream.Position = 0;
                using (var reader = new StreamReader(memoryStream))
                {
                    return await reader.ReadToEndAsync();
                }
            }
        }
    }
}