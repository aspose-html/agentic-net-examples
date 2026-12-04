// Load a markdown file, locate the second list item in the first unordered list, remove it using RemoveChild, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Sample Document\n\n- First item\n- Second item\n- Third item\n";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Locate the first unordered list
            HTMLCollection uls = document.GetElementsByTagName("ul");
            if (uls.Length > 0)
            {
                Element ul = (Element)uls[0];

                // Locate the second list item within this list
                HTMLCollection lis = ul.GetElementsByTagName("li");
                if (lis.Length > 1)
                {
                    Element secondLi = (Element)lis[1];

                    // Remove the second list item
                    if (secondLi.ParentNode != null)
                    {
                        secondLi.ParentNode.RemoveChild(secondLi);
                    }
                }
            }

            // Save the modified document back to markdown
            MarkdownSaveOptions mdOptions = new MarkdownSaveOptions();
            document.Save(outputPath, mdOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}