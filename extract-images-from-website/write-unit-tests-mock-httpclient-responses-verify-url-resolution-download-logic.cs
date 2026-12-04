// Write unit tests that mock HttpClient responses to verify URL resolution and download logic.

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aspose.Html;

class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly Dictionary<string, byte[]> _responses = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

    public void AddResponse(string url, byte[] content)
    {
        _responses[url] = content;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (_responses.TryGetValue(request.RequestUri.ToString(), out var content))
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new System.Net.Http.ByteArrayContent(content)
            };
            return Task.FromResult(response);
        }

        var notFound = new HttpResponseMessage(HttpStatusCode.NotFound);
        return Task.FromResult(notFound);
    }
}

class Program
{
    static byte[] DownloadResource(string baseUrl, string relativeUrl, HttpClient client)
    {
        // Resolve the URL using Aspose.Html.Url
        var resolvedUrl = new Aspose.Html.Url(relativeUrl, baseUrl);
        string absolute = resolvedUrl.Href;

        // Download the content
        return client.GetByteArrayAsync(absolute).GetAwaiter().GetResult();
    }

    static void TestUrlResolutionAndDownload()
    {
        // Arrange
        string baseUrl = "https://example.com/folder/";
        string relativePath1 = "image.png";
        string relativePath2 = "/root.png";

        byte[] expectedBytes1 = new byte[] { 1, 2, 3 };
        byte[] expectedBytes2 = new byte[] { 9, 8, 7, 6 };

        var handler = new MockHttpMessageHandler();
        var resolvedUrl1 = new Aspose.Html.Url(relativePath1, baseUrl).Href;
        var resolvedUrl2 = new Aspose.Html.Url(relativePath2, baseUrl).Href;
        handler.AddResponse(resolvedUrl1, expectedBytes1);
        handler.AddResponse(resolvedUrl2, expectedBytes2);

        var client = new HttpClient(handler);

        // Act
        byte[] actualBytes1 = DownloadResource(baseUrl, relativePath1, client);
        byte[] actualBytes2 = DownloadResource(baseUrl, relativePath2, client);

        // Assert
        if (actualBytes1.Length != expectedBytes1.Length)
            throw new Exception("Test failed: Length mismatch for first download.");

        for (int i = 0; i < actualBytes1.Length; i++)
            if (actualBytes1[i] != expectedBytes1[i])
                throw new Exception("Test failed: Content mismatch for first download.");

        if (actualBytes2.Length != expectedBytes2.Length)
            throw new Exception("Test failed: Length mismatch for second download.");

        for (int i = 0; i < actualBytes2.Length; i++)
            if (actualBytes2[i] != expectedBytes2[i])
                throw new Exception("Test failed: Content mismatch for second download.");

        Console.WriteLine("All URL resolution and download tests passed.");
    }

    static void Main(string[] args)
    {
        try
        {
            TestUrlResolutionAndDownload();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}