// Support extraction of favicon.ico files by handling link elements with rel='shortcut icon'.

using System;
using System.IO;
using System.Net.Http;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a shortcut icon link
            string htmlContent = "<html><head><link rel='shortcut icon' href='https://example.com/favicon.ico'></head><body></body></html>";

            // Load HTML from string (base URI is required)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to find link elements with rel='shortcut icon'
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                "//link[@rel='shortcut icon']",
                document,
                document.CreateNSResolver(document),
                Aspose.Html.Dom.XPath.XPathResultType.Any,
                null);

            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                var linkElement = node as Aspose.Html.HTMLLinkElement;
                if (linkElement != null)
                {
                    string faviconUrl = linkElement.Href;
                    Console.WriteLine($"Found favicon URL: {faviconUrl}");

                    // Download and save the favicon file
                    using (var httpClient = new HttpClient())
                    {
                        byte[] data = httpClient.GetByteArrayAsync(faviconUrl).Result;
                        string fileName = Path.GetFileName(new Uri(faviconUrl).AbsolutePath);
                        if (string.IsNullOrEmpty(fileName))
                        {
                            fileName = "favicon.ico";
                        }
                        File.WriteAllBytes(fileName, data);
                        Console.WriteLine($"Saved favicon to: {fileName}");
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