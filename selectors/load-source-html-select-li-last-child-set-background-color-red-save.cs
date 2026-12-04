// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to red, and save to style_li_last_child_red.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_li_last_child_red.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul><ul><li>Only</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var nodeList = document.QuerySelectorAll("li:last-child");

            foreach (var node in nodeList)
            {
                if (node is Aspose.Html.HTMLElement element)
                {
                    element.Style.BackgroundColor = "red";
                }
            }

            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}