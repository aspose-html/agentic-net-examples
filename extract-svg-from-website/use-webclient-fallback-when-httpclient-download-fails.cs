// Use WebClient as a fallback when HttpClient download fails.

using System;
using System.IO;
using System.Net;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";

            // Try downloading with HttpClient
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    HttpResponseMessage response = httpClient.GetAsync(url).Result;
                    response.EnsureSuccessStatusCode();
                    byte[] contentBytes = response.Content.ReadAsByteArrayAsync().Result;

                    using (MemoryStream stream = new MemoryStream(contentBytes))
                    {
                        Aspose.Html.Url baseUri = new Aspose.Html.Url(url);
                        using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(stream, baseUri))
                        {
                            string html = ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML;
                            Console.WriteLine(html);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Fallback to WebClient if HttpClient fails
                try
                {
                    using (WebClient webClient = new WebClient())
                    {
                        byte[] contentBytes = webClient.DownloadData(url);

                        using (MemoryStream stream = new MemoryStream(contentBytes))
                        {
                            Aspose.Html.Url baseUri = new Aspose.Html.Url(url);
                            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(stream, baseUri))
                            {
                                string html = ((Aspose.Html.HTMLElement)document.DocumentElement).OuterHTML;
                                Console.WriteLine(html);
                            }
                        }
                    }
                }
                catch (Exception exFallback)
                {
                    Console.WriteLine("Fallback download failed: " + exFallback.Message);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected error: " + ex.Message);
        }
    }
}