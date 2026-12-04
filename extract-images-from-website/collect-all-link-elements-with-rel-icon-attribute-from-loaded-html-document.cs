// Collect all <link> elements with rel='icon' attribute from the loaded HTML document.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <link rel='icon' href='icon1.png'>
    <link rel='stylesheet' href='style.css'>
    <link rel='icon' href='icon2.ico'>
</head>
<body></body>
</html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <link> elements
            Aspose.Html.Collections.HTMLCollection linkElements = document.GetElementsByTagName("link");

            var iconLinks = new List<Dictionary<string, string>>();

            for (int i = 0; i < linkElements.Length; i++)
            {
                Aspose.Html.Dom.Element link = linkElements[i] as Aspose.Html.Dom.Element;
                if (link != null)
                {
                    string rel = link.GetAttribute("rel");
                    if (!string.IsNullOrEmpty(rel) && rel.Equals("icon", StringComparison.OrdinalIgnoreCase))
                    {
                        string href = link.GetAttribute("href");
                        var item = new Dictionary<string, string>
                        {
                            { "rel", rel },
                            { "href", href }
                        };
                        iconLinks.Add(item);
                    }
                }
            }

            Console.WriteLine("Collected <link rel='icon'> elements:");
            foreach (var dict in iconLinks)
            {
                Console.WriteLine($" href = {dict["href"]}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}