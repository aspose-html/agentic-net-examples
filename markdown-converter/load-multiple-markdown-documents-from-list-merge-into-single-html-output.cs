// Load multiple Markdown documents from a list and merge them into a single HTML output file.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define markdown source files
            List<string> markdownFiles = new List<string>
            {
                "doc1.md",
                "doc2.md",
                "doc3.md"
            };

            // Create sample markdown files if they do not exist
            if (!File.Exists("doc1.md"))
                File.WriteAllText("doc1.md", "# Document 1\n\nThis is the first markdown document.", Encoding.UTF8);
            if (!File.Exists("doc2.md"))
                File.WriteAllText("doc2.md", "## Document 2\n\nSecond document content goes here.", Encoding.UTF8);
            if (!File.Exists("doc3.md"))
                File.WriteAllText("doc3.md", "### Document 3\n\nThird document with **bold** text.", Encoding.UTF8);

            // Collect body HTML from each converted document
            StringBuilder mergedBodyBuilder = new StringBuilder();

            foreach (string mdPath in markdownFiles)
            {
                // Convert markdown file to HTMLDocument
                HTMLDocument mdDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(mdPath);

                // Extract body inner HTML
                HTMLElement bodyElement = mdDoc.QuerySelector("body") as HTMLElement;
                if (bodyElement != null)
                {
                    mergedBodyBuilder.AppendLine(bodyElement.InnerHTML);
                }
            }

            // Build merged HTML content
            string mergedHtml = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"/></head><body>"
                                + mergedBodyBuilder.ToString()
                                + "</body></html>";

            // Create a new HTMLDocument from the merged content
            HTMLDocument mergedDoc = new HTMLDocument(mergedHtml, "about:blank");

            // Define output path
            string outputPath = "merged_output.html";

            // Save merged document
            mergedDoc.Save(outputPath);

            // Output result
            Console.WriteLine(mergedDoc.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}