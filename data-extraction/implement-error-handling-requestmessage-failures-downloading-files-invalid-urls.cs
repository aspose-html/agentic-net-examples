// Implement error handling for RequestMessage failures when downloading files from invalid URLs.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Net;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML document to obtain the network service context
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument())
            {
                // List of URLs to download (including an invalid one)
                string[] urls = new string[]
                {
                    "https://example.com",
                    "https://invalid.invalid"
                };

                List<string> errors = new List<string>();

                foreach (string urlString in urls)
                {
                    // Prepare request
                    Aspose.Html.Url url = new Aspose.Html.Url(urlString);
                    Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(url);

                    // Send request using the document's network context
                    Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);

                    // Check for success
                    if (!response.IsSuccess)
                    {
                        errors.Add(string.Format("Failed to download '{0}'. Status: {1}", urlString, response.StatusCode));
                    }
                    else
                    {
                        // Optionally read content (not used further in this example)
                        byte[] contentBytes = response.Content.ReadAsByteArray();
                        // For demonstration, we could output the size
                        System.Console.WriteLine($"Successfully downloaded '{urlString}'. Bytes received: {contentBytes.Length}");
                    }
                }

                // Report any errors
                if (errors.Count > 0)
                {
                    System.Console.WriteLine("Download errors:");
                    foreach (string error in errors)
                    {
                        System.Console.WriteLine(error);
                    }
                }
                else
                {
                    System.Console.WriteLine("All downloads completed successfully.");
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}