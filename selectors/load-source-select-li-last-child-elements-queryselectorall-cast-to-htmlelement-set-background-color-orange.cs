// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to orange, and save to style_li_last_child_orange.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_li_last_child_orange.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all li:last-child elements
            var nodeList = document.QuerySelectorAll("li:last-child");

            // Apply orange background to each matched element
            foreach (var node in nodeList)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.SetProperty("background-color", "orange");
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}