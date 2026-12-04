// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), cast each match to HTMLElement and set Style.BackgroundColor to green, and save to style_li_last_child_green.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_li_last_child_green.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("li:last-child");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "green";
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