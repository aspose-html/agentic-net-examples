// Load source.html, select all div elements with QuerySelectorAll("div"), cast each match to HTMLElement and set Style.BackgroundColor to red, and save to style_div_red.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "style_div_red.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div>First</div><div>Second</div></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "red";
            }

            document.Save(outputPath);
            Console.WriteLine("Div elements styled and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}