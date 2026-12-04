// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute style to "background-color:gray;", and save to setstyle_li_last_child_gray.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_li_last_child_gray.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<ul>
<li>Item 1</li>
<li>Item 2</li>
<li>Item 3</li>
</ul>
<ol>
<li>First</li>
<li>Second</li>
<li>Third</li>
</ol>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all li elements that are the last child of their parent
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("li:last-child");

            // Set the style attribute for each selected element
            foreach (Node node in nodeList)
            {
                Element element = node as Element;
                if (element != null)
                {
                    element.SetAttribute("style", "background-color:gray;");
                }
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}