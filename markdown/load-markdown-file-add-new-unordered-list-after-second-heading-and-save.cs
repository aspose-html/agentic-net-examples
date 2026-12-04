// Load a markdown file, add a new unordered list after the second heading and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input markdown file path
            string inputPath = "input.md";
            // Output HTML file path
            string outputPath = "output.html";

            // Ensure a sample markdown file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
@"# Title
## First Heading
Some text under first heading.
## Second Heading
Some text under second heading.
### Third Heading
More content.");
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);
            Aspose.Html.HTMLElement body = doc.Body;

            // Find all heading elements
            Aspose.Html.Collections.NodeList headings = doc.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            if (headings.Length < 2)
            {
                Console.WriteLine("The document does not contain at least two headings.");
                return;
            }

            // Get the second heading
            Aspose.Html.Dom.Element secondHeading = headings[1] as Aspose.Html.Dom.Element;

            // Create unordered list
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // First list item
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "#item1");
            a1.AppendChild(doc.CreateTextNode("Item 1"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            // Second list item
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            Aspose.Html.HTMLAnchorElement a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "#item2");
            a2.AppendChild(doc.CreateTextNode("Item 2"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Insert the list after the second heading
            Aspose.Html.Dom.Node nextSibling = secondHeading.NextSibling;
            if (nextSibling != null)
                body.InsertBefore(ul, nextSibling);
            else
                body.AppendChild(ul);

            // Save the modified document
            doc.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}