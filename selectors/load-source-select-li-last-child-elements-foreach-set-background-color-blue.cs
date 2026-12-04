// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute style to "background-color:blue;", and save to setstyle_li_last_child_blue.html.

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
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><ul><li>First</li><li>Second</li><li>Third</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            HTMLDocument document = new HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("li:last-child");

            foreach (HTMLElement element in elements)
            {
                element.SetAttribute("style", "background-color:blue;");
            }

            string outputPath = "setstyle_li_last_child_blue.html";
            document.Save(outputPath);

            Console.WriteLine("Processing completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}