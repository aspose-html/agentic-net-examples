// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to blue, and save to style_li_last_child_blue.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_li_last_child_blue.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<ul><li>Item 1</li><li>Item 2</li></ul>" +
                                    "<ul><li>First</li><li>Second</li><li>Third</li></ul>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all li:last-child elements
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("li:last-child");

            // Apply blue background to each selected element
            foreach (var node in nodeList)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "blue";
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}