// For a supplied Markdown document, build an UnorderedList where each item contains a Text node and an InlineLink node, then save.

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample markdown content
            string markdown = @"
- First item https://example.com/first
- Second item https://example.com/second
- Third item https://example.com/third
";

            // Parse markdown lines into items
            List<(string Text, string Link)> items = new List<(string, string)>();
            foreach (var line in markdown.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var trimmed = line.Trim();
                if (trimmed.StartsWith("-"))
                {
                    // Remove leading dash and split by space to get text and link
                    var parts = trimmed.Substring(1).Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        string link = parts[parts.Length - 1];
                        string text = string.Join(" ", parts, 0, parts.Length - 1);
                        items.Add((text, link));
                    }
                }
            }

            // Create HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = doc.Body;

            // Create unordered list element
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            foreach (var item in items)
            {
                // Create list item
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)doc.CreateElement("li");

                // Text node before the link
                Aspose.Html.Dom.Text textNode = doc.CreateTextNode(item.Text + " ");
                ((Aspose.Html.Dom.Node)li).AppendChild(textNode);

                // Anchor element
                Aspose.Html.HTMLAnchorElement a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
                a.SetAttribute("href", item.Link);
                Aspose.Html.Dom.Text linkText = doc.CreateTextNode("Link");
                ((Aspose.Html.Dom.Node)a).AppendChild(linkText);

                // Append anchor to list item
                ((Aspose.Html.Dom.Node)li).AppendChild(a);

                // Append list item to unordered list
                ((Aspose.Html.Dom.Node)ul).AppendChild(li);
            }

            // Append unordered list to body
            ((Aspose.Html.Dom.Node)body).AppendChild(ul);

            // Save the document
            string outputPath = "output.html";
            doc.Save(outputPath);
            Console.WriteLine($"HTML document saved to '{outputPath}'.");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}