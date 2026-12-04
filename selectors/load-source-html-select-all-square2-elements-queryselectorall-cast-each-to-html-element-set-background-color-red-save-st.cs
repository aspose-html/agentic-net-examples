// Load source.html, select all .square2 elements with QuerySelectorAll(".square2"), cast each match to HTMLElement and set Style.BackgroundColor to red, and save to style_square2_red.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_square2_red.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><style>.square2{width:100px;height:100px;background-color:blue;}</style></head><body><div class='square2'></div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var elements = document.QuerySelectorAll(".square2");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "red";
            }
            document.Save(outputPath);
            System.Console.WriteLine("Processing completed. Output saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}