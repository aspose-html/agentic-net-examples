// Replace footnote reference markers with inline explanatory text to simplify reading for users.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with footnote references
            string htmlContent = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<p>This is a sentence with a footnote reference<a href=""#fn1"">[1]</a>.</p>
<p>Another reference<a href=""#fn2"">[2]</a> in the text.</p>
<ol id=""footnotes"">
<li id=""fn1"">First footnote explanation.</li>
<li id=""fn2"">Second footnote explanation.</li>
</ol>
</body>
</html>";

            // Load HTML from string (use two‑argument constructor with a dummy base URI)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all footnote reference links (href starts with '#fn')
            var footnoteLinks = document.QuerySelectorAll("a[href^='#fn']");

            foreach (Aspose.Html.Dom.Node linkNode in footnoteLinks)
            {
                var linkElement = linkNode as Aspose.Html.HTMLElement;
                if (linkElement == null) continue;

                string href = linkElement.GetAttribute("href"); // e.g., "#fn1"
                if (string.IsNullOrEmpty(href) || !href.StartsWith("#")) continue;

                string footnoteId = href.Substring(1); // remove leading '#'
                var footnoteItem = document.GetElementById(footnoteId) as Aspose.Html.HTMLElement;
                if (footnoteItem == null) continue;

                string footnoteText = footnoteItem.TextContent.Trim();

                // Create a text node with the footnote explanation
                var textNode = document.CreateTextNode(footnoteText) as Aspose.Html.Dom.Text;
                if (textNode == null) continue;

                // Replace the link with the inline footnote text
                var parent = linkElement.ParentNode;
                if (parent != null)
                {
                    parent.ReplaceChild(textNode, linkElement);
                }
            }

            // Save the modified HTML to a file
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            // Output the resulting HTML to console
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}