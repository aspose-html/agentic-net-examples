// Load source.html, add 'class' attribute 'highlight' to element selected by '.promo' selector, and save as result4.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result4.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div class=\"promo\">Sample promo</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".promo");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                element.SetAttribute("class", "highlight");
            }

            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}