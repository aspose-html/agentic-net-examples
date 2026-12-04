// Load source.html, select all li:last-child elements with QuerySelectorAll("li:last-child"), foreach element set attribute title to "Header", and save to title_li_last_child_header.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "title_li_last_child_header.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><ul><li>Item 1</li><li>Item 2</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll("li:last-child");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("title", "Header");
            }
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}