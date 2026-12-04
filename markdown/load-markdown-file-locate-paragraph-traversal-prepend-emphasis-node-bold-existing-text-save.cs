// Load a markdown file, locate a paragraph using traversal, prepend an Emphasis node for bold before existing text, and save.

using System;
using System.IO;

class ParagraphFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n is Aspose.Html.HTMLParagraphElement)
            return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
        return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        string inputPath = "sample.md";
        string outputPath = "output.html";

        // Create a minimal markdown file if it does not exist
        if (!File.Exists(inputPath))
        {
            File.WriteAllText(inputPath, "This is a sample paragraph.\n\nAnother paragraph.");
        }

        try
        {
            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Traverse to find the first paragraph element
            Aspose.Html.Dom.Traversal.INodeIterator iterator = document.CreateNodeIterator(
                document.Body,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ELEMENT,
                new ParagraphFilter());

            Aspose.Html.Dom.Node node;
            while ((node = iterator.NextNode()) != null)
            {
                Aspose.Html.HTMLParagraphElement paragraph = node as Aspose.Html.HTMLParagraphElement;
                if (paragraph != null)
                {
                    // Create <strong> element with bold text
                    Aspose.Html.HTMLElement strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
                    Aspose.Html.Dom.Text boldText = document.CreateTextNode("Bold: ");
                    strong.AppendChild(boldText);

                    // Prepend the <strong> element to the paragraph
                    paragraph.InsertBefore(strong, paragraph.FirstChild);
                    break; // modify only the first paragraph
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Modified document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}