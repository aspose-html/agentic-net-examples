// Find links with a title attribute via XPath and write each title to link_titles.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with links
            string htmlContent = @"
                <html>
                    <body>
                        <a href='https://example.com/page1' title='First Page'>Link 1</a>
                        <a href='https://example.com/page2'>Link 2</a>
                        <a href='https://example.com/page3' title='Third Page'>Link 3</a>
                    </body>
                </html>";

            // Load HTML document from string
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // XPath to select <a> elements that have a title attribute
                string xpath = "//a[@title]";

                // Evaluate XPath expression
                IXPathResult result = document.Evaluate(
                    xpath,
                    document,
                    null,
                    XPathResultType.Any,
                    null);

                List<string> titles = new List<string>();
                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    // Cast to Element to access attributes
                    Element element = node as Element;
                    if (element != null)
                    {
                        string title = element.GetAttribute("title");
                        if (!string.IsNullOrEmpty(title))
                        {
                            titles.Add(title);
                        }
                    }
                }

                // Write titles to file
                string outputPath = "link_titles.txt";
                File.WriteAllLines(outputPath, titles);
                Console.WriteLine($"Found {titles.Count} link titles. Written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}