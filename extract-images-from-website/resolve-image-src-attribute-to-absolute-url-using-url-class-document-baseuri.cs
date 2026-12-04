// Resolve each image src attribute to an absolute URL using Url class and document BaseURI.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file with images if it does not exist
            string htmlFilePath = "sample.html";
            if (!File.Exists(htmlFilePath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src=""images/pic1.png"" alt=""Pic1"" />
    <img src=""https://example.com/absolute.jpg"" alt=""Absolute"" />
    <img src=""/rooted.png"" alt=""Rooted"" />
</body>
</html>";
                File.WriteAllText(htmlFilePath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFilePath);

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            // Resolve each src to an absolute URL and print it
            for (int i = 0; i < images.Length; i++)
            {
                Aspose.Html.Dom.Element imageElement = (Aspose.Html.Dom.Element)images[i];
                string src = imageElement.GetAttribute("src");
                if (string.IsNullOrEmpty(src))
                    continue;

                Aspose.Html.Url absoluteUrl = new Aspose.Html.Url(src, document.BaseURI);
                Console.WriteLine(absoluteUrl.Href);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}