// Load a markdown file, replace the first InlineImage's source with "newimage.jpg" by recreating node, and save.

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
            string markdownContent = "# Sample\n\nThis is a sample markdown with an image.\n\n![Alt text](oldimage.png)";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Find the first <img> element
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            if (images.Length > 0)
            {
                Aspose.Html.Dom.Element oldImg = images[0] as Aspose.Html.Dom.Element;
                Aspose.Html.Dom.Node parent = oldImg.ParentNode;

                // Recreate the <img> element with a new source
                Aspose.Html.Dom.Element newImg = (Aspose.Html.Dom.Element)document.CreateElement("img");
                newImg.SetAttribute("src", "newimage.jpg");

                // Replace the old image with the new one
                parent.InsertBefore(newImg, oldImg);
                parent.RemoveChild(oldImg);
            }

            // Save the modified HTML document
            string savePath = "output.html";
            document.Save(savePath);
            Console.WriteLine($"Document saved to: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}