// Escape special Markdown characters in all text nodes to prevent unintended formatting.

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>Hello *world* _test_ `code` and [link](https://example.com)</p></body></html>";

            // Load HTML from string using two‑argument constructor
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a node iterator that walks all text nodes
            var iterator = document.CreateNodeIterator(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_TEXT,
                null);

            Aspose.Html.Dom.Node textNode;
            while ((textNode = iterator.NextNode()) != null)
            {
                // Escape markdown characters in the text node value
                string original = textNode.NodeValue;
                string escaped = EscapeMarkdown(original);
                textNode.NodeValue = escaped;
            }

            // Output the resulting HTML
            Console.WriteLine(document.DocumentElement.OuterHTML);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    private static string EscapeMarkdown(string input)
    {
        if (input == null)
            return null;

        // Escape backslash first
        string result = input.Replace("\\", "\\\\");
        // Escape markdown special characters
        var specials = new Dictionary<string, string>
        {
            { "`", "\\`" },
            { "*", "\\*" },
            { "_", "\\_" },
            { "{", "\\{" },
            { "}", "\\}" },
            { "[", "\\[" },
            { "]", "\\]" },
            { "(", "\\(" },
            { ")", "\\)" },
            { "#", "\\#" },
            { "+", "\\+" },
            { "-", "\\-" },
            { ".", "\\." },
            { "!", "\\!" }
        };

        foreach (var kvp in specials)
        {
            result = result.Replace(kvp.Key, kvp.Value);
        }

        return result;
    }
}