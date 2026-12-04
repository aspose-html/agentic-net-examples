// Traverse DOM from DocumentElement, list all anchor href attributes, and write them to links.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><a href=\"https://example.com\">Example</a><a href=\"page2.html\">Page2</a></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Dom.Element rootElement = document.DocumentElement;
                Aspose.Html.Collections.HTMLCollection anchorCollection = rootElement.GetElementsByTagName("a");
                System.Collections.Generic.List<string> hrefList = new System.Collections.Generic.List<string>();

                for (int i = 0; i < anchorCollection.Length; i++)
                {
                    Aspose.Html.Dom.Element anchor = anchorCollection[i] as Aspose.Html.Dom.Element;
                    if (anchor != null)
                    {
                        string href = anchor.GetAttribute("href");
                        if (!string.IsNullOrEmpty(href))
                        {
                            hrefList.Add(href);
                        }
                    }
                }

                string outputFile = "links.txt";
                System.IO.File.WriteAllLines(outputFile, hrefList);
                System.Console.WriteLine($"Extracted {hrefList.Count} links to {outputFile}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}