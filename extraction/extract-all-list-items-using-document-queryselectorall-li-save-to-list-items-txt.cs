// Extract all list items using document.QuerySelectorAll('li') and save to list_items.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string inputPath = "sample.html";
            string outputPath = "list_items.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<ul>
<li>First item</li>
<li>Second item</li>
<li>Third item</li>
</ul>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Query all <li> elements
            Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll("li");

            // Collect inner HTML of each list item
            List<string> lines = new List<string>();
            for (int i = 0; i < nodes.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)nodes[i];
                lines.Add(element.InnerHTML);
            }

            // Save the extracted list items to a text file
            File.WriteAllLines(outputPath, lines);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}