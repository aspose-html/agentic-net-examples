// Extract text from ".timeline li" elements using document.QuerySelectorAll('.timeline li') and save to timeline_events.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "timeline_events.txt";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><ul class=\"timeline\"><li>Event 1</li><li>Event 2</li></ul></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            HTMLDocument document = new HTMLDocument(inputPath);
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll(".timeline li");

            List<string> lines = new List<string>();
            for (int i = 0; i < elements.Length; i++)
            {
                HTMLElement element = elements[i] as HTMLElement;
                if (element != null)
                {
                    lines.Add(element.InnerHTML);
                }
            }

            File.WriteAllLines(outputPath, lines);
            Console.WriteLine($"Extracted {lines.Count} items to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}