// Batch download files from a list of URLs, naming each file based on its original filename.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // List of URLs to download
            List<string> urls = new List<string>
            {
                "https://example.com/sample1.jpg",
                "https://example.com/sample2.png",
                "https://example.com/sample3.pdf"
            };

            // Output folder
            string outputFolder = "DownloadedFiles";
            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            foreach (string urlString in urls)
            {
                // Create URL object
                Aspose.Html.Url url = new Aspose.Html.Url(urlString);

                // Use a temporary HTMLDocument to access the network API
                using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument())
                {
                    // Create request and send it
                    Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);
                    Aspose.Html.Net.ResponseMessage response = doc.Context.Network.Send(request);

                    if (response.IsSuccess)
                    {
                        // Read content bytes
                        byte[] contentBytes = response.Content.ReadAsByteArray();

                        // Determine file name from URL
                        string fileName = Path.GetFileName(urlString);
                        if (string.IsNullOrEmpty(fileName))
                            fileName = Guid.NewGuid().ToString();

                        // Save to output folder
                        string savePath = Path.Combine(outputFolder, fileName);
                        File.WriteAllBytes(savePath, contentBytes);
                        Console.WriteLine($"Downloaded: {urlString} -> {savePath}");
                    }
                    else
                    {
                        Console.WriteLine($"Failed to download {urlString}. Status: {response.StatusCode}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}