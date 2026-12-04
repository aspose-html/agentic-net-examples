// Extract navigation link text and URLs using document.QuerySelectorAll('nav a'), reading TextContent and href, and save to navigation_links.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with navigation links
            string htmlContent = @"
                <html>
                    <body>
                        <nav>
                            <a href='https://example.com/home'>Home</a>
                            <a href='https://example.com/about'>About Us</a>
                            <a href='https://example.com/contact'>Contact</a>
                        </nav>
                    </body>
                </html>";

            // Load HTML document from string
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Select all anchor elements inside <nav>
                Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("nav a");

                List<string> lines = new List<string>();

                for (int i = 0; i < nodeList.Length; i++)
                {
                    Aspose.Html.Dom.Node node = nodeList[i];
                    Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        string text = element.TextContent != null ? element.TextContent.Trim() : string.Empty;
                        string href = element.GetAttribute("href") ?? string.Empty;
                        lines.Add($"{text}\t{href}");
                    }
                }

                // Save extracted links to a text file
                File.WriteAllLines("navigation_links.txt", lines);
            }

            Console.WriteLine("Navigation links have been extracted to navigation_links.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}