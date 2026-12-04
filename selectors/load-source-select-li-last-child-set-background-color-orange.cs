// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute style to "background-color:orange;", and save to setstyle_li_last_child_orange.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_li_last_child_orange.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body>" +
                                    "<ul><li>Item 1</li><li>Item 2</li></ul>" +
                                    "<ul><li>A</li><li>B</li><li>C</li></ul>" +
                                    "</body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Select all li:last-child elements
            var nodeList = document.QuerySelectorAll("li:last-child");

            // Set the style attribute for each selected element
            foreach (Aspose.Html.Dom.Node node in nodeList)
            {
                if (node is Aspose.Html.Dom.Element element)
                {
                    element.SetAttribute("style", "background-color:orange;");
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