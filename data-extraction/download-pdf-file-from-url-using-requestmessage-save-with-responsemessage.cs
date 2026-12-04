// Download a PDF file from a given URL using RequestMessage and save it with ResponseMessage.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com/sample.pdf";
            string outputPath = Path.Combine(Path.GetTempPath(), "downloaded.pdf");

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument())
            {
                Aspose.Html.Url requestUrl = new Aspose.Html.Url(url);
                Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(requestUrl);
                Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);

                if (!response.IsSuccess)
                {
                    Console.WriteLine($"Failed to download PDF. Status code: {response.StatusCode}");
                    return;
                }

                byte[] contentBytes = response.Content.ReadAsByteArray();
                File.WriteAllBytes(outputPath, contentBytes);
                Console.WriteLine($"PDF downloaded successfully to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}