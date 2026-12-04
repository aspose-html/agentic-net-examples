// Minify the HTML document by collapsing whitespace and removing optional closing tags.

using System;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html>\n<html>\n<head>\n    <title> Sample </title>\n</head>\n<body>\n    <p>   Hello   World!   </p>\n    <ul>\n        <li>Item 1</li>\n        <li>Item 2</li>\n    </ul>\n</body>\n</html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            string originalHtml = document.DocumentElement.OuterHTML;

            // Collapse whitespace between tags
            string minified = Regex.Replace(originalHtml, @">\s+<", "><");
            // Collapse multiple spaces/tabs/newlines into a single space
            minified = Regex.Replace(minified, @"\s+", " ");
            minified = minified.Trim();

            // Remove optional closing tags
            string[] optionalTags = new string[]
            {
                "p", "li", "dt", "dd", "tr", "th", "td",
                "option", "optgroup", "colgroup", "thead",
                "tbody", "tfoot"
            };
            foreach (string tag in optionalTags)
            {
                minified = Regex.Replace(minified, $@"</{tag}>", "", RegexOptions.IgnoreCase);
            }

            Console.WriteLine("Original HTML:");
            Console.WriteLine(originalHtml);
            Console.WriteLine("\nMinified HTML:");
            Console.WriteLine(minified);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}