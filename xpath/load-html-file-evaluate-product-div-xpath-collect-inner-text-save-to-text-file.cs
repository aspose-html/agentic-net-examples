// Load an HTML file, evaluate "//div[@class='product']" XPath, collect inner text, and save to a text file.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><div class='product'>Product 1</div><div class='product'>Product 2</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                IXPathResult xpathResult = document.Evaluate(
                    "//div[@class='product']",
                    document,
                    null,
                    XPathResultType.UnorderedNodeIterator,
                    null);

                List<string> productTexts = new List<string>();
                Node node;
                while ((node = xpathResult.IterateNext()) != null)
                {
                    Element element = node as Element;
                    if (element != null)
                    {
                        productTexts.Add(element.TextContent);
                    }
                }

                string outputPath = "products.txt";
                File.WriteAllLines(outputPath, productTexts);
                Console.WriteLine($"Extracted {productTexts.Count} product(s) to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}