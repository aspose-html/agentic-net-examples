// Validate that every footnote definition is referenced somewhere in the document to avoid orphaned notes.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with footnote definitions and references
            string htmlContent = "<html><body>" +
                                 "<p>Example text<sup id=\"ref1\"><a href=\"#fn1\">1</a></sup></p>" +
                                 "<p>Another reference<sup id=\"ref2\"><a href=\"#fn2\">2</a></sup></p>" +
                                 "<ol>" +
                                 "<li id=\"fn1\">Footnote 1.</li>" +
                                 "<li id=\"fn2\">Footnote 2.</li>" +
                                 "<li id=\"fn3\">Footnote 3 (orphan).</li>" +
                                 "</ol>" +
                                 "</body></html>";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Collect footnote definition IDs (e.g., <li id="fn...">)
            System.Collections.Generic.List<string> definitionIds = new System.Collections.Generic.List<string>();
            HTMLCollection liElements = document.GetElementsByTagName("li");
            for (int i = 0; i < liElements.Length; i++)
            {
                HTMLElement li = (HTMLElement)liElements[i];
                string id = li.Id;
                if (!string.IsNullOrEmpty(id) && id.StartsWith("fn"))
                {
                    definitionIds.Add(id);
                }
            }

            // Collect referenced footnote IDs from anchor hrefs (e.g., href="#fn...")
            System.Collections.Generic.List<string> referencedIds = new System.Collections.Generic.List<string>();
            HTMLCollection anchorElements = document.GetElementsByTagName("a");
            for (int i = 0; i < anchorElements.Length; i++)
            {
                HTMLElement a = (HTMLElement)anchorElements[i];
                string href = a.GetAttribute("href");
                if (!string.IsNullOrEmpty(href) && href.StartsWith("#fn"))
                {
                    // Strip leading '#'
                    string refId = href.Substring(1);
                    referencedIds.Add(refId);
                }
            }

            // Validate that every footnote definition is referenced
            bool hasOrphans = false;
            foreach (string defId in definitionIds)
            {
                if (!referencedIds.Contains(defId))
                {
                    Console.WriteLine($"Orphaned footnote definition detected: id=\"{defId}\"");
                    hasOrphans = true;
                }
            }

            // Optionally, report references to undefined footnotes
            foreach (string refId in referencedIds)
            {
                if (!definitionIds.Contains(refId))
                {
                    Console.WriteLine($"Reference to undefined footnote: href=\"#{refId}\"");
                    hasOrphans = true;
                }
            }

            if (!hasOrphans)
            {
                Console.WriteLine("All footnote definitions are properly referenced.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}