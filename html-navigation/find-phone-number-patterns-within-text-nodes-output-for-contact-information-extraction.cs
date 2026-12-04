// Find phone number patterns within text nodes and output them for contact information extraction.

using System;
using System.Text.RegularExpressions;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            string html = @"<html><body>
                <p>Contact: 123-456-7890</p>
                <div>Phone: (555) 123 4567</div>
                <span>Another number: +1 (800) 555-0199</span>
                </body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                IXPathResult result = document.Evaluate(
                    "//text()",
                    document,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                Node node;
                while ((node = result.IterateNext()) != null)
                {
                    string text = node.TextContent;
                    MatchCollection matches = Regex.Matches(
                        text,
                        @"\b(?:\+?\d{1,2}\s*)?(?:\(\d{3}\)|\d{3})[-.\s]?\d{3}[-.\s]?\d{4}\b");

                    foreach (Match match in matches)
                    {
                        Console.WriteLine(match.Value);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}