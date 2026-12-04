// Create a console application that accepts a URL argument and saves the downloaded file to the current directory.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string urlString = args.Length > 0 ? args[0] : "https://example.com";
            Aspose.Html.Url url = new Aspose.Html.Url(urlString);
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();
            Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);
            byte[] contentBytes = response.Content.ReadAsByteArray();

            string fileName = Path.GetFileName(url.Pathname);
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = "downloaded.html";
            }

            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            File.WriteAllBytes(outputPath, contentBytes);
            Console.WriteLine($"File saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}