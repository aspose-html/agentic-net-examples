// Remove an unordered list node from a loaded markdown document using RemoveChild and save.

using System;
using System.IO;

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
                string sample = "# Sample Document\n\n- First item\n- Second item\n\nSome additional text.";
                File.WriteAllText(inputPath, sample);
            }

            // Load the markdown document
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Find the first unordered list (<ul>) node and remove it
            Aspose.Html.Collections.HTMLCollection ulCollection = document.GetElementsByTagName("ul");
            if (ulCollection.Length > 0)
            {
                Aspose.Html.Dom.Element ulElement = (Aspose.Html.Dom.Element)ulCollection[0];
                if (ulElement.ParentNode != null)
                {
                    ulElement.ParentNode.RemoveChild(ulElement);
                }
            }

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions saveOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            document.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}