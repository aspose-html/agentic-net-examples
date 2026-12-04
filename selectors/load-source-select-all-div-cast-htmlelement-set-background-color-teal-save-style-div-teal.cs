// Load source.html, select all div elements with QuerySelectorAll("div"), cast each match to HTMLElement and set Style.BackgroundColor to teal, and save to style_div_teal.html.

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
            string outputPath = "style_div_teal.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div>Sample Div 1</div><div>Sample Div 2</div><p>Paragraph</p></body></html>");
            }

            HTMLDocument document = new HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");

            foreach (HTMLElement element in elements)
            {
                element.Style.BackgroundColor = "teal";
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