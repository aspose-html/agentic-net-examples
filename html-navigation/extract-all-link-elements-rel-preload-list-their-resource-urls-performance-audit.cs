// Extract all link elements with rel="preload" and list their resource URLs for performance audit.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Net;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"<html><head>" +
                                 @"<link rel='preload' href='style.css' as='style'>" +
                                 @"<link rel='preload' href='script.js' as='script'>" +
                                 @"<link rel='stylesheet' href='main.css'>" +
                                 @"</head><body></body></html>";

            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                HTMLCollection linkElements = document.GetElementsByTagName("link");
                List<string> preloadUrls = new List<string>();

                for (int i = 0; i < linkElements.Length; i++)
                {
                    Element link = linkElements[i] as Element;
                    if (link == null) continue;

                    string rel = link.GetAttribute("rel");
                    if (string.IsNullOrEmpty(rel) ||
                        !rel.Equals("preload", StringComparison.OrdinalIgnoreCase))
                        continue;

                    string href = link.GetAttribute("href");
                    if (string.IsNullOrEmpty(href)) continue;

                    Url resolvedUrl = new Url(href, document.BaseURI);
                    preloadUrls.Add(resolvedUrl.Href);
                }

                Console.WriteLine("Preload resource URLs:");
                foreach (string url in preloadUrls)
                {
                    Console.WriteLine(url);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}