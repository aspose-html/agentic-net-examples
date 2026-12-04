// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to yellow, and save to style_li_last_child_yellow.html.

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
            string outputPath = "style_li_last_child_yellow.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul><ul><li>First</li><li>Second</li><li>Last</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all li:last-child elements
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("li:last-child");

            // Apply yellow background to each matched element
            foreach (Node node in nodeList)
            {
                HTMLElement element = node as HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "yellow";
                }
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}