// Convert a Markdown file to a DOCX after applying CSS that changes table border colors through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "document.md";
            string savePath = "document-output.docx";

            // Create a minimal Markdown file with a table
            string markdownContent = "# Sample Table\n\n| Header 1 | Header 2 |\n|----------|----------|\n| Cell 1   | Cell 2   |\n| Cell 3   | Cell 4   |\n";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown file to HTMLDocument
            using (HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Ensure <head> element exists
                HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                // Create a <style> element with CSS to change table border colors
                HTMLStyleElement styleElement = document.CreateElement("style") as HTMLStyleElement;
                styleElement.TextContent = "table { border: 2px solid red; border-collapse: collapse; } th, td { border: 1px solid blue; padding: 4px; }";

                // Append the style to the head
                head.AppendChild(styleElement);

                // Convert the modified HTMLDocument to DOCX
                DocSaveOptions options = new DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine("Conversion completed. DOCX saved at " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}