// Merge two Markdown documents while preserving heading hierarchy and inserting a separator comment.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown files
            string mdPath1 = "doc1.md";
            string mdPath2 = "doc2.md";
            File.WriteAllText(mdPath1, "# Title One\n\nContent of the first document.\n");
            File.WriteAllText(mdPath2, "## Title Two\n\nContent of the second document.\n");

            // Convert markdown files to HTML documents
            Aspose.Html.HTMLDocument doc1 = Aspose.Html.Converters.Converter.ConvertMarkdown(mdPath1);
            Aspose.Html.HTMLDocument doc2 = Aspose.Html.Converters.Converter.ConvertMarkdown(mdPath2);

            // Extract body inner HTML
            string bodyHtml1 = ((Aspose.Html.HTMLElement)doc1.Body).InnerHTML;
            string bodyHtml2 = ((Aspose.Html.HTMLElement)doc2.Body).InnerHTML;

            // Merge HTML with a separator comment
            string mergedHtmlContent = $"<html><head></head><body>{bodyHtml1}<!-- Separator -->{bodyHtml2}</body></html>";

            // Create a new HTML document from merged content
            Aspose.Html.HTMLDocument mergedDoc = new Aspose.Html.HTMLDocument(mergedHtmlContent, "about:blank");

            // Save merged HTML to a temporary file
            string mergedHtmlPath = "merged.html";
            mergedDoc.Save(mergedHtmlPath);

            // Prepare Markdown save options
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            mdOptions.Features = Aspose.Html.Saving.MarkdownFeatures.Link | Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Convert merged HTML to Markdown
            string mergedMdPath = "merged.md";
            Aspose.Html.Converters.Converter.ConvertHTML(mergedHtmlPath, mdOptions, mergedMdPath);

            Console.WriteLine("Merged markdown file created at: " + Path.GetFullPath(mergedMdPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}