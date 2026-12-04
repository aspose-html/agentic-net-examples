// Parse the <base> tag in the HTML document to correctly resolve relative SVG URLs.

using System;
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
            // Sample HTML containing a <base> tag and an SVG with a relative image URL
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <base href=""https://example.com/assets/"" />
</head>
<body>
    <svg width=""200"" height=""200\"">
        <image href=""images/picture.png"" width=""200"" height=""200\""/>
    </svg>
</body>
</html>";

            // Load the document with a placeholder base URI
            var placeholderBase = "about:blank";
            var doc = new Aspose.Html.HTMLDocument(htmlContent, placeholderBase);

            // Retrieve the <base> element and its href attribute
            HTMLCollection baseElements = doc.GetElementsByTagName("base");
            string baseHref = placeholderBase;
            if (baseElements.Length > 0 && baseElements[0] is HTMLElement baseElement)
            {
                baseHref = baseElement.GetAttribute("href");
            }

            // Retrieve the <image> element inside the SVG
            HTMLCollection imageElements = doc.GetElementsByTagName("image");
            if (imageElements.Length == 0)
            {
                Console.WriteLine("No <image> element found in the SVG.");
                return;
            }

            // Resolve the relative URL using Aspose.Html.Url
            if (imageElements[0] is SVGImageElement svgImage)
            {
                string relativeHref = svgImage.GetAttribute("href");
                var resolvedUrl = new Aspose.Html.Url(relativeHref, baseHref);
                Console.WriteLine("Base href: " + baseHref);
                Console.WriteLine("Relative image href: " + relativeHref);
                Console.WriteLine("Resolved absolute URL: " + resolvedUrl.Href);
            }
            else
            {
                Console.WriteLine("The found <image> element is not an SVGImageElement.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}