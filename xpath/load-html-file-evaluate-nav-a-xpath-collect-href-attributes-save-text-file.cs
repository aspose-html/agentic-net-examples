// Load an HTML file, evaluate "//nav//a" XPath, collect href attributes, and save to a text file.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "links.txt";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><body><nav><a href=\"https://example.com/page1\">Page1</a><a href=\"https://example.com/page2\">Page2</a></nav></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                        "//nav//a",
                        document,
                        null,
                        Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                        null);

                    var hrefList = new System.Collections.Generic.List<string>();

                    Aspose.Html.Dom.Node node;
                    while ((node = xpathResult.IterateNext()) != null)
                    {
                        Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                        if (element != null)
                        {
                            string href = element.GetAttribute("href");
                            if (!string.IsNullOrEmpty(href))
                            {
                                hrefList.Add(href);
                            }
                        }
                    }

                    System.IO.File.WriteAllLines(outputPath, hrefList);
                }

                System.Console.WriteLine("Href attributes extracted and saved to links.txt");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}