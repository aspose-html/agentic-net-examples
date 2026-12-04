// Load a markdown file, replace an existing InlineImage node with a new InlineImage node referencing "newimage.png", and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "sample.md";
            string savePath = "output.md";

            // Create a minimal markdown file with an image if it doesn't exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "![old](oldimage.png)");
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Find the first image element
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            if (images.Length > 0)
            {
                Aspose.Html.HTMLImageElement oldImg = (Aspose.Html.HTMLImageElement)images[0];

                // Create a new image element referencing the new image
                Aspose.Html.HTMLImageElement newImg = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
                newImg.SetAttribute("src", "newimage.png");

                // Replace the old image with the new one
                oldImg.ParentNode.ReplaceChild(newImg, oldImg);
            }

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion and replacement completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}