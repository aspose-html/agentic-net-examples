// Download multiple files sequentially by iterating over a list of URLs and saving each response uniquely.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = "DownloadedFiles";
            Directory.CreateDirectory(outputDir);

            string[] urls = new string[]
            {
                "https://example.com",
                "https://example.com/about"
            };

            for (int i = 0; i < urls.Length; i++)
            {
                string url = urls[i];
                var document = new Aspose.Html.HTMLDocument();
                var request = new Aspose.Html.Net.RequestMessage(url);
                var response = document.Context.Network.Send(request);
                byte[] contentBytes = response.Content.ReadAsByteArray();

                var uri = new Uri(url);
                string fileName = Path.GetFileName(uri.LocalPath);
                if (string.IsNullOrEmpty(fileName))
                {
                    fileName = "index.html";
                }
                string uniqueFileName = $"{i}_{fileName}";
                string outputPath = Path.Combine(outputDir, uniqueFileName);
                File.WriteAllBytes(outputPath, contentBytes);
                Console.WriteLine($"Saved {url} to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}