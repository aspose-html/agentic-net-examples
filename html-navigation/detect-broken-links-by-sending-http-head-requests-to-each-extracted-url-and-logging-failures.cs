// Detect broken links by sending HTTP HEAD requests to each extracted URL and logging failures.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputUrl = "https://example.com";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputUrl);
            System.Collections.Generic.List<string> brokenLinks = new System.Collections.Generic.List<string>();

            foreach (Aspose.Html.Dom.Element linkElement in document.Links)
            {
                string href = linkElement.GetAttribute("href");
                if (string.IsNullOrEmpty(href))
                    continue;

                Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(href, document.BaseURI);
                Aspose.Html.Net.RequestMessage request = new Aspose.Html.Net.RequestMessage(resolvedUrl);
                Aspose.Html.Net.ResponseMessage response = document.Context.Network.Send(request);
                if ((int)response.StatusCode >= 400)
                {
                    brokenLinks.Add(resolvedUrl.ToString());
                }
            }

            Console.WriteLine("Broken links found:");
            foreach (string url in brokenLinks)
            {
                Console.WriteLine(url);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}