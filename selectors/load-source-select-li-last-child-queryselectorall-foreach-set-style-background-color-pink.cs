// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute style to "background-color:pink;", and save to setstyle_li_last_child_pink.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "setstyle_li_last_child_pink.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><ul><li>Item 1</li><li>Item 2</li></ul><ul><li>First</li><li>Second</li><li>Third</li></ul></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("li:last-child");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("style", "background-color:pink;");
            }

            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}