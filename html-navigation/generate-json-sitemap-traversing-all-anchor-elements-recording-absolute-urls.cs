// Generate a JSON sitemap by traversing all anchor elements and recording their absolute URLs.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><a href=\"page1.html\">Page 1</a><a href=\"https://external.com/page2\">External</a></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "https://example.com/"))
            {
                Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");
                System.Collections.Generic.List<string> urls = new System.Collections.Generic.List<string>();
                for (int i = 0; i < anchors.Length; i++)
                {
                    Aspose.Html.Dom.Element link = (Aspose.Html.Dom.Element)anchors[i];
                    string href = link.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        Aspose.Html.Url absoluteUrl = new Aspose.Html.Url(href, document.BaseURI);
                        urls.Add(absoluteUrl.Href);
                    }
                }
                string json = System.Text.Json.JsonSerializer.Serialize(urls, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                string outputPath = "sitemap.json";
                System.IO.File.WriteAllText(outputPath, json);
                System.Console.WriteLine($"Sitemap generated with {urls.Count} URLs at {outputPath}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}