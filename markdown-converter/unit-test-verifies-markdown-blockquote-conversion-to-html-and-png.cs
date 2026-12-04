// Create a unit test that verifies Markdown blockquote conversion to HTML and then to PNG.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample markdown with a blockquote
            string markdownPath = "sample.md";
            string markdownContent = @"> This is a blockquote
> spanning multiple lines.";
            File.WriteAllText(markdownPath, markdownContent);

            // Convert markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Verify that the resulting HTML contains a blockquote element
            Aspose.Html.Collections.NodeList blockquotes = document.QuerySelectorAll("blockquote");
            if (blockquotes == null || blockquotes.Length == 0)
            {
                Console.WriteLine("Test Failed: No blockquote element found in the converted HTML.");
                return;
            }

            // Convert the HTMLDocument to PNG
            string pngPath = "output.png";
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, pngPath);

            // Verify that the PNG file was created and has content
            if (!File.Exists(pngPath) || new FileInfo(pngPath).Length == 0)
            {
                Console.WriteLine("Test Failed: PNG file was not created or is empty.");
                return;
            }

            Console.WriteLine("Test Passed: Blockquote conversion to HTML and PNG succeeded.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}