// Extract header navigation anchor text and URLs using document.QuerySelectorAll('header nav a[href]'), reading TextContent and href, and save to header_nav_links.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<html><body><header><nav><a href='page1.html'>Page 1</a><a href='page2.html'>Page 2</a></nav></header></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("header nav a[href]");
            var lines = new List<string>();
            for (int i = 0; i < nodeList.Length; i++)
            {
                var element = nodeList[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    string text = element.TextContent != null ? element.TextContent.Trim() : string.Empty;
                    string href = element.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        lines.Add($"{text}\t{href}");
                    }
                }
            }
            File.WriteAllLines("header_nav_links.txt", lines);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}