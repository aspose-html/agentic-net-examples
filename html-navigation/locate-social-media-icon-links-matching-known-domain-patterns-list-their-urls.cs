// Locate social media icon links by matching known domain patterns and list their URLs.

using System;
using System.Collections.Generic;

namespace SocialMediaLinkExtractor
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = @"<html><body>" +
                              "<a href='https://facebook.com/profile'><img src='fb.png'></a>" +
                              "<a href='https://twitter.com/user'><img src='tw.png'></a>" +
                              "<a href='https://example.com'>Home</a>" +
                              "<a href='https://linkedin.com/in/username'>LinkedIn</a>" +
                              "</body></html>";

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
                {
                    List<string> socialLinks = new List<string>();
                    string[] domains = new string[]
                    {
                        "facebook.com",
                        "twitter.com",
                        "instagram.com",
                        "linkedin.com",
                        "youtube.com",
                        "pinterest.com",
                        "tiktok.com"
                    };

                    foreach (Aspose.Html.Dom.Element linkElement in document.Links)
                    {
                        string href = linkElement.GetAttribute("href");
                        if (string.IsNullOrEmpty(href))
                            continue;

                        foreach (string domain in domains)
                        {
                            if (href.IndexOf(domain, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                socialLinks.Add(href);
                                break;
                            }
                        }
                    }

                    Console.WriteLine("Social media links found:");
                    foreach (string url in socialLinks)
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
}