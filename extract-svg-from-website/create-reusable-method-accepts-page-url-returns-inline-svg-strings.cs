// Create a reusable method that accepts a page URL and returns a list of extracted inline SVG strings.

using System;
using System.Collections.Generic;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string url = "https://example.com";
            List<string> svgList = ExtractInlineSvgs(url);
            Console.WriteLine($"Found {svgList.Count} inline SVG(s) in {url}.");
            for (int i = 0; i < svgList.Count; i++)
            {
                Console.WriteLine($"--- SVG {i + 1} ---");
                Console.WriteLine(svgList[i]);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static List<string> ExtractInlineSvgs(string pageUrl)
    {
        var document = new Aspose.Html.HTMLDocument(pageUrl);
        Aspose.Html.Collections.HTMLCollection svgs = document.GetElementsByTagName("svg");
        var result = new List<string>();
        for (int i = 0; i < svgs.Length; i++)
        {
            Aspose.Html.HTMLElement svgElement = (Aspose.Html.HTMLElement)svgs[i];
            result.Add(svgElement.OuterHTML);
        }
        return result;
    }
}