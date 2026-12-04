// Implement asynchronous file download using Document.SendAsync and await the response before saving.

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Net;

class Program
{
    static async Task Main()
    {
        try
        {
            string urlString = "https://example.com";
            var url = new Aspose.Html.Url(urlString);
            var request = new Aspose.Html.Net.RequestMessage(url);

            using (var document = new Aspose.Html.HTMLDocument())
            {
                // Perform the request asynchronously using Task.Run (SendAsync is not available)
                var response = await Task.Run(() => document.Context.Network.Send(request));

                if (response.IsSuccess)
                {
                    byte[] contentBytes = response.Content.ReadAsByteArray();
                    string outputPath = "downloaded_content.bin";
                    File.WriteAllBytes(outputPath, contentBytes);
                    Console.WriteLine($"Downloaded {contentBytes.Length} bytes to {outputPath}");
                }
                else
                {
                    Console.WriteLine($"Download failed. Status code: {response.StatusCode}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}