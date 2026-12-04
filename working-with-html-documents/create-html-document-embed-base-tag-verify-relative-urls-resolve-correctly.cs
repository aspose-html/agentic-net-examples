// Create an HTML document, embed a base tag, and verify relative URLs resolve correctly.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><base href=\"https://example.com/subdir/\"/></head><body><img src=\"image.png\"/></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            if (images.Length > 0)
            {
                Aspose.Html.Dom.Element imgElement = images[0];
                string src = imgElement.GetAttribute("src");
                Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(src, document.BaseURI);
                System.Console.WriteLine($"Resolved URL: {resolvedUrl.Href}");
            }
            else
            {
                System.Console.WriteLine("No <img> element found.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}