// Implement a retry policy with exponential backoff for transient failures when downloading large files.

using System;
using System.IO;
using System.Net.Http;
using System.Threading;

namespace RetryExample
{
    public sealed class RetryMessageHandler : Aspose.Html.Net.MessageHandler
    {
        private readonly int _maxRetries;
        public RetryMessageHandler(int maxRetries)
        {
            _maxRetries = maxRetries;
        }

        public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
        {
            for (int attempt = 0; attempt <= _maxRetries; attempt++)
            {
                Next(context);
                int statusCode = (int)context.Response.StatusCode;
                if (statusCode < 500)
                {
                    break;
                }
                int delay = (int)Math.Pow(2, attempt) * 1000;
                Thread.Sleep(delay);
            }
        }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                Aspose.Html.Services.INetworkService networkService = configuration.GetService<Aspose.Html.Services.INetworkService>();
                networkService.MessageHandlers.Add(new RetryMessageHandler(3));

                string url = "https://example.com/largefile.mhtml";
                string downloadPath = "largefile.mhtml";
                string pdfPath = "output.pdf";
                int maxAttempts = 3;

                DownloadFileWithRetry(url, downloadPath, maxAttempts);
                ConvertMhtmlToPdfWithRetry(downloadPath, pdfPath, maxAttempts, configuration);
                Console.WriteLine("Download and conversion completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void DownloadFileWithRetry(string url, string outputPath, int maxAttempts)
        {
            Exception lastException = null;
            using (HttpClient client = new HttpClient())
            {
                for (int attempt = 1; attempt <= maxAttempts; attempt++)
                {
                    try
                    {
                        using (HttpResponseMessage response = client.GetAsync(url).Result)
                        {
                            response.EnsureSuccessStatusCode();
                            using (Stream contentStream = response.Content.ReadAsStreamAsync().Result)
                            using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
                            {
                                contentStream.CopyTo(fileStream);
                            }
                        }
                        return;
                    }
                    catch (Exception ex) when (ex is IOException || ex is HttpRequestException)
                    {
                        lastException = ex;
                        int delay = (int)Math.Pow(2, attempt - 1) * 1000;
                        Thread.Sleep(delay);
                    }
                }
            }
            throw lastException ?? new Exception("Download failed without captured exception.");
        }

        static void ConvertMhtmlToPdfWithRetry(string inputPath, string outputPath, int maxAttempts, Aspose.Html.Configuration configuration)
        {
            Exception lastException = null;
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    using (Stream stream = File.OpenRead(inputPath))
                    {
                        Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    }
                    return;
                }
                catch (IOException ex)
                {
                    lastException = ex;
                    int delay = (int)Math.Pow(2, attempt - 1) * 1000;
                    Thread.Sleep(delay);
                }
                catch (UnauthorizedAccessException ex)
                {
                    lastException = ex;
                    int delay = (int)Math.Pow(2, attempt - 1) * 1000;
                    Thread.Sleep(delay);
                }
            }
            throw lastException ?? new Exception("Conversion failed without captured exception.");
        }
    }
}