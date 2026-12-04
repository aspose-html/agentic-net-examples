// Load source.html, select all div elements with QuerySelectorAll("div"), foreach element set attribute style to "background-color:gray;", and save to setstyle_div_gray.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div>First</div><div>Second</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");

            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("style", "background-color:gray;");
            }

            string outputPath = "setstyle_div_gray.html";
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}