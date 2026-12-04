// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute style to "background-color:green;", and save to setstyle_div_green.html.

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
            string outputPath = "setstyle_div_green.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><div>First</div><p>Paragraph</p><div>Second</div></body></html>");
            }

            HTMLDocument document = new HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");
            foreach (HTMLElement element in elements)
            {
                element.SetAttribute("style", "background-color:green;");
            }
            document.Save(outputPath);
            Console.WriteLine("Saved modified HTML to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}