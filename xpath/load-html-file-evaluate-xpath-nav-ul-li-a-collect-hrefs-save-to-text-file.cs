// Load an HTML file, evaluate XPathResultType.Any expression "//nav//ul/li/a" XPath, collect hrefs, and save to a text file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<html><body><nav><ul><li><a href='https://example.com/page1'>Page1</a></li><li><a href='https://example.com/page2'>Page2</a></li></ul></nav></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate("//nav//ul/li/a", document, null, Aspose.Html.Dom.XPath.XPathResultType.Any, null);
                List<string> hrefs = new List<string>();
                Aspose.Html.Dom.Node node = result.IterateNext();
                while (node != null)
                {
                    Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        string href = element.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            hrefs.Add(href);
                        }
                    }
                    node = result.IterateNext();
                }

                string outputPath = "links.txt";
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    foreach (string href in hrefs)
                    {
                        writer.WriteLine(href);
                    }
                }

                Console.WriteLine($"Extracted {hrefs.Count} href(s) to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}