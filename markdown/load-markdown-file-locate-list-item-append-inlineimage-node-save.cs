// Load a markdown file, locate a list item, append an InlineImage node to it, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a sample markdown file
            string sourcePath = "sample.md";
            string markdown = "# Sample Document\n\n- First item\n- Second item";
            File.WriteAllText(sourcePath, markdown);

            // Convert markdown to HTMLDocument
            var document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Locate the first list item (<li>) and append an inline image
            var listItems = document.GetElementsByTagName("li");
            if (listItems.Length > 0)
            {
                var firstItem = listItems[0];
                var img = document.CreateElement("img");
                img.SetAttribute("src", "https://example.com/image.png");
                img.SetAttribute("alt", "Inline Image");
                firstItem.AppendChild(img);
            }

            // Save the modified document as HTML
            string outputPath = "output.html";
            var saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Markdown converted, image appended, and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}