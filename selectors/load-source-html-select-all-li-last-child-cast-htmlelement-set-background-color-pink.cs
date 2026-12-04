// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to pink, and save to style_li_last_child_pink.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_li_last_child_pink.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul><ul><li>First</li><li>Second</li><li>Third</li></ul></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var nodeList = document.QuerySelectorAll("li:last-child");

            foreach (var node in nodeList)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.SetProperty("background-color", "pink");
                }
            }

            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}