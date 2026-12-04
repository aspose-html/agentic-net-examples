// Create a RequestMessage with custom headers and use it to download an image file from a URL.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string imageUrl = "https://example.com/sample.png";
            string outputPath = "downloaded_image.png";

            var document = new Aspose.Html.HTMLDocument();
            var url = new Aspose.Html.Url(imageUrl);
            var request = new Aspose.Html.Net.RequestMessage(url);
            request.Headers.Add("User-Agent", "AsposeHTMLExample");
            request.Headers.Add("X-Custom-Header", "MyValue");

            var response = document.Context.Network.Send(request);
            if (!response.IsSuccess)
            {
                throw new Exception("Failed to download the image.");
            }

            byte[] contentBytes = response.Content.ReadAsByteArray();
            File.WriteAllBytes(outputPath, contentBytes);
            Console.WriteLine($"Image saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}