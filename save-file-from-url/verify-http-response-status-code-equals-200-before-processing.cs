// Verify the HTTP response status code equals 200 before processing.

using System;
using System.Net.Http;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define the URL to load
            string url = "https://example.com";

            // Perform HTTP request and verify status code
            using (HttpClient httpClient = new HttpClient())
            {
                HttpResponseMessage response = httpClient.GetAsync(url).Result;
                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException($"HTTP request failed with status code {(int)response.StatusCode}");
                }

                // Read HTML content
                string htmlContent = response.Content.ReadAsStringAsync().Result;

                // Load HTML content into Aspose.HTML document
                using (HTMLDocument document = new HTMLDocument(htmlContent, url))
                {
                    // Example processing: output the document title
                    Console.WriteLine("Document title: " + document.Title);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}