// Extract the theme‑color meta tag value for use in progressive web app configuration.

using System;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a theme-color meta tag
            string htmlContent = "<!DOCTYPE html><html><head><meta name=\"theme-color\" content=\"#ff0000\"></head><body></body></html>";

            // Load the HTML document from the string (use two‑argument constructor)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select meta tags with name='theme-color'
            Aspose.Html.Collections.NodeList metaElements = document.QuerySelectorAll("meta[name='theme-color']");

            string themeColor = null;
            foreach (Node node in metaElements)
            {
                HTMLElement element = node as HTMLElement;
                if (element != null)
                {
                    themeColor = element.GetAttribute("content");
                    if (!string.IsNullOrEmpty(themeColor))
                        break;
                }
            }

            Console.WriteLine("Theme color meta tag value: " + (themeColor ?? "not found"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}