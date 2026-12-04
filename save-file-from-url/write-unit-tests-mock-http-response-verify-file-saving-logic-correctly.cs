// Write unit tests that mock the HTTP response to verify the file saving logic works correctly.

using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class MockHttpMessageHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK);
        if (request.RequestUri.AbsoluteUri == "http://localhost/test.html")
        {
            string html = "<html><body><h1>Test Document</h1></body></html>";
            response.Content = new StringContent(html, Encoding.UTF8, "text/html");
        }
        else
        {
            response.StatusCode = HttpStatusCode.NotFound;
            response.Content = new StringContent(string.Empty);
        }
        return Task.FromResult(response);
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Mock HTTP response
            var handler = new MockHttpMessageHandler();
            var httpClient = new HttpClient(handler);
            string htmlContent = httpClient.GetStringAsync("http://localhost/test.html").Result;

            // Prepare temporary directory and files
            string tempDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlTest");
            Directory.CreateDirectory(tempDir);
            string htmlPath = Path.Combine(tempDir, "test.html");
            File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
            string pdfPath = Path.Combine(tempDir, "output.pdf");

            // Load HTML document and convert to PDF
            using (HTMLDocument document = new HTMLDocument(htmlPath))
            {
                PdfSaveOptions options = new PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, pdfPath);
            }

            // Verify conversion result
            if (!File.Exists(pdfPath) || new FileInfo(pdfPath).Length == 0)
            {
                throw new Exception("PDF conversion failed: file missing or empty.");
            }
            Console.WriteLine("Conversion verification passed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}