// Analyze a Markdown AST, remove the first ordered list, and serialize the modified document.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown content and output path
            string markdownContent = "# Sample Document\n\n1. First item\n2. Second item\n\nSome intermediate text.\n\n1. Another list\n2. Second item in second list\n";
            string outputPath = "output.md";

            // Convert markdown to HTMLDocument
            using (MemoryStream markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdownContent)))
            {
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Remove the first ordered list (<ol>)
                Aspose.Html.HTMLOListElement firstOl = document.QuerySelector("ol") as Aspose.Html.HTMLOListElement;
                if (firstOl != null && firstOl.ParentNode != null)
                {
                    firstOl.ParentNode.RemoveChild(firstOl);
                }

                // Convert the modified HTMLDocument back to Markdown and save
                Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);
            }

            // Output result
            Console.WriteLine("Conversion completed. Modified markdown saved at " + Path.GetFullPath(outputPath));
            Console.WriteLine("Modified Markdown Content:");
            Console.WriteLine(File.ReadAllText(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}