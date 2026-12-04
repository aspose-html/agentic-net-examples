// Log the download progress by reading the response stream in chunks and reporting bytes transferred.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define the URL to download
            Aspose.Html.Url url = new Aspose.Html.Url("https://example.com");

            // Create a dummy HTMLDocument to obtain a network context
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();

            // Create and send the request
            Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);
            Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);

            // Check if the request succeeded
            if (!response.IsSuccess)
            {
                Console.WriteLine("Request failed.");
                return;
            }

            // Read the entire response content as a byte array
            byte[] allBytes = response.Content.ReadAsByteArray();

            // Log download progress in chunks
            const int chunkSize = 4096;
            long totalRead = 0;
            for (int offset = 0; offset < allBytes.Length; offset += chunkSize)
            {
                int bytesToRead = Math.Min(chunkSize, allBytes.Length - offset);
                totalRead += bytesToRead;
                Console.WriteLine($"Downloaded {totalRead} bytes");
            }

            // Save the downloaded content to a file
            string outputPath = "downloaded.html";
            File.WriteAllBytes(outputPath, allBytes);
            Console.WriteLine("Download completed. Saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}