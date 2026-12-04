// Use QuerySelectorAll("table td a[href], table th a[href]") to locate links inside cells and output URLs to TXT.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample HTML file with a table containing links
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table>
<tr><th><a href=""https://example.com/header1"">Header Link 1</a></th></tr>
<tr><td><a href=""https://example.com/cell1"">Cell Link 1</a></td></tr>
<tr><td>No link here</td></tr>
<tr><th><a href=""https://example.com/header2"">Header Link 2</a></th></tr>
<tr><td><a href=""https://example.com/cell2"">Cell Link 2</a></td></tr>
</table>
</body>
</html>";
            string inputPath = "sample.html";
            System.IO.File.WriteAllText(inputPath, htmlContent);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all links inside table cells (td or th)
            Aspose.Html.Collections.NodeList linkNodes = document.QuerySelectorAll("table td a[href], table th a[href]");

            // Collect href values
            System.Collections.Generic.List<string> urls = new System.Collections.Generic.List<string>();
            for (int i = 0; i < linkNodes.Length; i++)
            {
                Node node = linkNodes[i];
                Element element = node as Element;
                if (element != null)
                {
                    string href = element.GetAttribute("href");
                    if (!string.IsNullOrEmpty(href))
                    {
                        urls.Add(href);
                    }
                }
            }

            // Output URLs to a text file
            string outputPath = "links.txt";
            System.IO.File.WriteAllLines(outputPath, urls);

            System.Console.WriteLine($"Extracted {urls.Count} link(s) to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}