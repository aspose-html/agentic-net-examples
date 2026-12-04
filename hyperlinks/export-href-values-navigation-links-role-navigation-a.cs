// Export href values of navigation links selected by [role='navigation'] a to navigation_links.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "navigation_links.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<nav role='navigation'>
    <a href='https://example.com/home'>Home</a>
    <a href='https://example.com/about'>About</a>
</nav>
<div role='navigation'>
    <a href='https://example.com/contact'>Contact</a>
</div>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Select all navigation links using the CSS selector
                Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("[role='navigation'] a");

                List<string> hrefs = new List<string>();

                for (int i = 0; i < nodeList.Length; i++)
                {
                    Element element = nodeList[i] as Element;
                    if (element != null)
                    {
                        string href = element.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            hrefs.Add(href);
                        }
                    }
                }

                // Write the href values to the output file
                File.WriteAllLines(outputPath, hrefs);
            }

            Console.WriteLine("Navigation links have been exported to navigation_links.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}