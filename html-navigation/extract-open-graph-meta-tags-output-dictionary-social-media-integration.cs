// Extract Open Graph meta tags and output them as a dictionary for social media integration.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML with Open Graph meta tags
            string htmlContent = "<!DOCTYPE html><html><head>" +
                                 "<meta property=\"og:title\" content=\"Example Title\"/>" +
                                 "<meta property=\"og:description\" content=\"An example description.\"/>" +
                                 "<meta property=\"og:image\" content=\"https://example.com/image.png\"/>" +
                                 "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\"/>" +
                                 "</head><body></body></html>";

            // Load HTML from string using two-argument constructor (content, baseUri)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Get all meta elements
                HTMLCollection metaElements = document.GetElementsByTagName("meta");

                // Dictionary to hold Open Graph properties
                Dictionary<string, string> openGraphData = new Dictionary<string, string>();

                // Iterate through meta elements
                for (int i = 0; i < metaElements.Length; i++)
                {
                    HTMLElement meta = (HTMLElement)metaElements[i];
                    string property = meta.GetAttribute("property");
                    if (!string.IsNullOrEmpty(property) && property.StartsWith("og:"))
                    {
                        string content = meta.GetAttribute("content");
                        if (!string.IsNullOrEmpty(content))
                        {
                            openGraphData[property] = content;
                        }
                    }
                }

                // Output the extracted Open Graph tags
                Console.WriteLine("Extracted Open Graph meta tags:");
                foreach (KeyValuePair<string, string> kvp in openGraphData)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}