// Resolve relative SVG URLs against the page's base URL before downloading.

using System;
using System.Net.Http;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Svg;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing an SVG with a relative image URL
            string htmlContent = "<html><body>" +
                                 "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
                                 "<image href='images/pic.png' width='100' height='100'/>" +
                                 "</svg>" +
                                 "</body></html>";

            // Base URL of the page
            Aspose.Html.Url baseUri = new Aspose.Html.Url("https://example.com/page.html");

            // Load HTML document with base URL
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Find all <svg> elements
            HTMLCollection svgCollection = document.GetElementsByTagName("svg");
            for (int i = 0; i < svgCollection.Length; i++)
            {
                Node svgNode = svgCollection[i];
                // Find all <image> elements inside the SVG
                HTMLCollection imageCollection = ((Element)svgNode).GetElementsByTagName("image");
                for (int j = 0; j < imageCollection.Length; j++)
                {
                    Node imageNode = imageCollection[j];
                    Element imageElement = (Element)imageNode;
                    string relativeUrl = imageElement.GetAttribute("href");
                    if (!string.IsNullOrEmpty(relativeUrl))
                    {
                        // Resolve relative URL against the page's base URL
                        Aspose.Html.Url resolvedUrl = new Aspose.Html.Url(relativeUrl, baseUri.Href);
                        Console.WriteLine($"Resolved URL: {resolvedUrl.Href}");

                        // Example download (optional)
                        using (HttpClient client = new HttpClient())
                        {
                            // Note: In a real scenario you would handle exceptions and verify the response.
                            var data = client.GetByteArrayAsync(resolvedUrl.Href).Result;
                            Console.WriteLine($"Downloaded {data.Length} bytes from {resolvedUrl.Href}");
                        }
                    }
                }
            }

            // Save the processed HTML (optional)
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}