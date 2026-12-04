// Convert Markdown footnotes to endnotes and adjust references accordingly throughout the document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown with footnotes
            string markdownContent = @"Here is some text with a footnote reference[^1].

Another paragraph with a second footnote[^2].

[^1]: This is the first footnote.
[^2]: This is the second footnote.";

            // Create source markdown file
            string sourcePath = "sample.md";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Process footnote list (assumed to be the first <ol> element)
            Aspose.Html.Collections.HTMLCollection olCollection = document.GetElementsByTagName("ol");
            if (olCollection.Length > 0)
            {
                Aspose.Html.Dom.Element olElement = olCollection[0] as Aspose.Html.Dom.Element;
                Aspose.Html.Collections.HTMLCollection liCollection = olElement.GetElementsByTagName("li");

                for (int i = 0; i < liCollection.Length; i++)
                {
                    Aspose.Html.Dom.Element li = liCollection[i] as Aspose.Html.Dom.Element;
                    string newId = "en" + (i + 1);
                    li.Id = newId; // rename footnote id to endnote id

                    // Update back‑reference link inside the footnote
                    Aspose.Html.Collections.HTMLCollection backLinks = li.GetElementsByTagName("a");
                    if (backLinks.Length > 0)
                    {
                        Aspose.Html.Dom.Element backLink = backLinks[0] as Aspose.Html.Dom.Element;
                        backLink.SetAttribute("href", "#enref" + (i + 1));
                    }
                }
            }

            // Update footnote references in the main text
            Aspose.Html.Collections.NodeList referenceLinks = document.QuerySelectorAll("sup a");
            for (int i = 0; i < referenceLinks.Length; i++)
            {
                Aspose.Html.Dom.Element anchor = referenceLinks[i] as Aspose.Html.Dom.Element;
                string href = anchor.GetAttribute("href"); // e.g., "#fn1"
                if (!string.IsNullOrEmpty(href) && href.StartsWith("#fn"))
                {
                    string numberPart = href.Substring(3); // get the numeric part
                    string newHref = "#en" + numberPart;
                    anchor.SetAttribute("href", newHref);

                    // Update the parent <sup> element's id
                    Aspose.Html.Dom.Element sup = anchor.ParentNode as Aspose.Html.Dom.Element;
                    if (sup != null)
                    {
                        sup.Id = "enref" + numberPart;
                    }
                }
            }

            // Save the modified HTML
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Conversion completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}