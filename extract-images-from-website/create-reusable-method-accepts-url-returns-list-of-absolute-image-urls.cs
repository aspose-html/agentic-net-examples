// Create a reusable method that accepts a URL and returns a list of absolute image URLs.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            List<string> imageUrls = GetAbsoluteImageUrls(url);
            Console.WriteLine($"Found {imageUrls.Count} image(s) in {url}:");
            foreach (string imgUrl in imageUrls)
            {
                Console.WriteLine(imgUrl);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static List<string> GetAbsoluteImageUrls(string url)
    {
        var result = new List<string>();
        var document = new Aspose.Html.HTMLDocument(url);
        var images = document.GetElementsByTagName("img");
        for (int i = 0; i < images.Length; i++)
        {
            var imgElement = (Aspose.Html.Dom.Element)images[i];
            string src = imgElement.GetAttribute("src");
            if (string.IsNullOrEmpty(src))
                continue;
            var absoluteUrl = new Aspose.Html.Url(src, document.BaseURI);
            result.Add(absoluteUrl.ToString());
        }
        return result;
    }
}