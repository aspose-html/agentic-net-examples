// Load an HTML page, extract its favicon link, download the image, and save as PNG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "favicon.png";

            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<html><head><link rel=\"icon\" href=\"https://example.com/favicon.ico\"/></head><body></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("link");
            string faviconUrl = null;
            for (int i = 0; i < links.Length; i++)
            {
                var link = links[i] as Aspose.Html.HTMLElement;
                if (link != null)
                {
                    string rel = link.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && rel.ToLower().Contains("icon"))
                    {
                        faviconUrl = link.GetAttribute("href");
                        break;
                    }
                }
            }

            if (string.IsNullOrEmpty(faviconUrl))
            {
                string baseUri = document.BaseURI;
                if (!string.IsNullOrEmpty(baseUri))
                {
                    if (!baseUri.EndsWith("/"))
                    {
                        int lastSlash = baseUri.LastIndexOf('/');
                        if (lastSlash >= 0)
                        {
                            baseUri = baseUri.Substring(0, lastSlash + 1);
                        }
                    }
                    faviconUrl = baseUri + "favicon.ico";
                }
                else
                {
                    faviconUrl = "https://example.com/favicon.ico";
                }
            }

            using (var httpClient = new System.Net.Http.HttpClient())
            {
                byte[] data = httpClient.GetByteArrayAsync(faviconUrl).Result;
                using (var ms = new System.IO.MemoryStream(data))
                {
                    using (var img = System.Drawing.Image.FromStream(ms))
                    {
                        img.Save(outputPath, System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
            }

            System.Console.WriteLine("Favicon saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}