// Load a markdown file, remove the nested UnorderedList from the third list item using RemoveChild and save.

using System;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Convert the markdown file to an HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get the third list item (<li>) in the document
            Aspose.Html.Collections.HTMLCollection liCollection = document.GetElementsByTagName("li");
            if (liCollection.Length > 2)
            {
                Aspose.Html.HTMLElement thirdLi = (Aspose.Html.HTMLElement)liCollection[2];

                // Find a nested unordered list (<ul>) inside the third list item
                Aspose.Html.Collections.HTMLCollection nestedUls = thirdLi.GetElementsByTagName("ul");
                if (nestedUls.Length > 0)
                {
                    Aspose.Html.HTMLElement nestedUl = (Aspose.Html.HTMLElement)nestedUls[0];

                    // Remove the nested unordered list from the third list item
                    thirdLi.RemoveChild(nestedUl);
                }
            }

            // Save the modified document back to markdown
            var markdownOptions = new MarkdownSaveOptions();
            document.Save(outputPath, markdownOptions);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}