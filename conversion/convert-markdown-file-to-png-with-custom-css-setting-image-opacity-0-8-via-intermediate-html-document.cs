// Convert a Markdown file to a PNG with custom CSS that sets image opacity to 0.8 through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.md";
            string outputPath = "output.png";

            // Create a minimal markdown file with an image
            string markdownContent = "# Sample Markdown\n\n![Sample Image](https://example.com/image.png)";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Inject custom CSS to set image opacity to 0.8
            HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                HTMLHeadElement head = (HTMLHeadElement)headCollection[0];
                HTMLStyleElement style = (HTMLStyleElement)document.CreateElement("style");
                style.InnerHTML = "img { opacity: 0.8; }";
                head.AppendChild(style);
            }

            // Set image save options for PNG format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

            // Convert the modified HTMLDocument to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Markdown has been converted to PNG successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}