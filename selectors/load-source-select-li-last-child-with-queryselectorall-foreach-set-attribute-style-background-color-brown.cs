// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute style to "background-color:brown;", and save to setstyle_li_last_child_brown.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_li_last_child_brown.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<ul><li>Item 1</li><li>Item 2</li></ul>" +
                                    "<ol><li>First</li><li>Second</li></ol>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll("li:last-child");

            foreach (Aspose.Html.Dom.Node node in nodeList)
            {
                if (node is Aspose.Html.HTMLElement element)
                {
                    element.SetAttribute("style", "background-color:brown;");
                }
            }

            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}