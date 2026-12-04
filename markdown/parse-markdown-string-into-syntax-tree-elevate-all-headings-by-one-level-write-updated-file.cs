// Parse a Markdown string into its syntax tree, elevate all headings by one level, and write the updated file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown content
            string markdownContent = "# Title\n## Section\n### Subsection\nSome text.";
            string inputPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "sample.md");
            System.IO.File.WriteAllText(inputPath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Elevate all headings by one level
            var headings = document.QuerySelectorAll("h1, h2, h3, h4, h5, h6");
            for (int i = 0; i < headings.Length; i++)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)headings[i];
                string tag = element.TagName.ToLower(); // e.g., "h2"
                int level = int.Parse(tag.Substring(1)); // current level
                int newLevel = Math.Max(1, level - 1); // elevate
                string newTag = "h" + newLevel;

                // Create new heading element with elevated level
                Aspose.Html.HTMLHeadingElement newHeading = (Aspose.Html.HTMLHeadingElement)document.CreateElement(newTag);
                newHeading.InnerHTML = element.InnerHTML;

                // Replace old heading with new one
                Aspose.Html.Dom.Node parent = element.ParentNode;
                if (parent != null)
                {
                    parent.ReplaceChild(newHeading, element);
                }
            }

            // Save the updated document back to markdown
            string outputPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "updated.md");
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);

            // Output result path
            System.Console.WriteLine("Updated markdown saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}