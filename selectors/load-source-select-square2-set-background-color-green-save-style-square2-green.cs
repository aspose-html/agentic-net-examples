// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), cast each match to HTMLElement and set Style.BackgroundColor to green, and save to style_square2_green.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_square2_green.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><style>.square2{width:100px;height:100px;background-color:red;}</style></head><body><div class='square2'></div><div class='square2'></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".square2");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "green";
            }
            document.Save(outputPath);
            Console.WriteLine("Modified document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}