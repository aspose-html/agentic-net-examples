// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute style to "background-color:green;", and save to setstyle_li_last_child_green.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_li_last_child_green.html";

            // Create a minimal source.html if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<ul><li>First</li><li>Second</li></ul>" +
                                    "<ul><li>Alpha</li><li>Beta</li><li>Gamma</li></ul>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Select all li:last-child elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("li:last-child");

            // Set style attribute for each selected element
            foreach (HTMLElement element in elements)
            {
                element.SetAttribute("style", "background-color:green;");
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