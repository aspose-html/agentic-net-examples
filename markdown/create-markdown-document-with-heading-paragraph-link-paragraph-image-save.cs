// Create a markdown document containing a heading, a paragraph with a link, a paragraph with an image, and save.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "sample.md";
            string savePath = "output.jpg";

            // Markdown content with heading, link, and image
            string markdownContent = "# Sample Heading\n\nThis is a [link](https://example.com).\n\n![Alt text](https://example.com/image.jpg)";

            // Create markdown file
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set image save options (JPEG)
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Jpeg);

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. Image saved at " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}