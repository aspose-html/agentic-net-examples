// Instantiate HTMLDocument, modify heading levels, and convert the updated HTML to Markdown with custom options.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string sourceHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Title</h1><h2>Subtitle</h2><p>Paragraph.</p></body></html>";
                // Load HTMLDocument from string content
                var document = new Aspose.Html.HTMLDocument(sourceHtml, "about:blank");

                // Increase heading levels (h1->h2, h2->h3, etc., up to h6)
                var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
                foreach (Aspose.Html.Dom.Node node in headings)
                {
                    var element = node as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        string tag = element.TagName; // e.g., "h1"
                        if (tag.Length == 2 && tag[0] == 'h')
                        {
                            int level = tag[1] - '0';
                            if (level < 6)
                            {
                                int newLevel = level + 1;
                                string newTag = "h" + newLevel;
                                var newElem = document.CreateElement(newTag) as Aspose.Html.HTMLElement;
                                // Move all child nodes to the new heading element
                                while (element.FirstChild != null)
                                {
                                    newElem.AppendChild(element.FirstChild);
                                }
                                element.ParentNode.ReplaceChild(newElem, element);
                            }
                        }
                    }
                }

                // Get the modified HTML as a string
                string updatedHtml = document.DocumentElement.OuterHTML;

                // Set up Markdown conversion options
                var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                mdOptions.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

                string savePath = "updated.md";

                // Convert the updated HTML to Markdown
                Aspose.Html.Converters.Converter.ConvertHTML(updatedHtml, mdOptions, savePath);

                Console.WriteLine("Conversion completed. Markdown saved at " + savePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}