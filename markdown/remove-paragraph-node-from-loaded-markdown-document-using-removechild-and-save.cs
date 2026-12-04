// Remove a paragraph node from a loaded markdown document using RemoveChild and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Converters;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Title\n\nThis is a paragraph to be removed.\n\nAnother paragraph.");
            }

            // Load markdown and convert to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Find the first paragraph element and remove it
            HTMLCollection paragraphs = document.GetElementsByTagName("p");
            if (paragraphs.Length > 0)
            {
                Node paragraph = paragraphs[0];
                if (paragraph.ParentNode != null)
                {
                    paragraph.ParentNode.RemoveChild(paragraph);
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}