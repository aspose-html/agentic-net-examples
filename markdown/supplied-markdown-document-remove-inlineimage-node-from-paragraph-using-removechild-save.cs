// For a supplied Markdown document, remove an InlineImage node from a paragraph using RemoveChild and then save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.md";
            if (!System.IO.File.Exists(sourcePath))
            {
                string markdownContent = "# Sample\n\nThis is a paragraph with an inline image ![Alt text](https://example.com/image.png) and more text.";
                System.IO.File.WriteAllText(sourcePath, markdownContent);
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            for (int i = 0; i < images.Length; i++)
            {
                Aspose.Html.Dom.Element img = (Aspose.Html.Dom.Element)images[i];
                if (img.ParentNode != null && img.ParentNode.NodeName == "p")
                {
                    img.ParentNode.RemoveChild(img);
                }
            }

            Aspose.Html.Saving.HTMLSaveOptions saveOptions = new Aspose.Html.Saving.HTMLSaveOptions();
            document.Save("output.html", saveOptions);

            System.Console.WriteLine("Processing completed. Output saved to output.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}