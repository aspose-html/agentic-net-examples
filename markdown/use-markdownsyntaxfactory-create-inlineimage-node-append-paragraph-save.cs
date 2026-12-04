// Use MarkdownSyntaxFactory to create an InlineImage node and append to a paragraph, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define markdown source path and content
            string sourcePath = "sample.md";
            string code = "# Sample Markdown\n\nThis is a paragraph with an inline image.\n\n![Alt text](image.png)";

            // Create the markdown file
            File.WriteAllText(sourcePath, code);
            Console.WriteLine($"Markdown file created at: {sourcePath}");

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set up image save options (JPEG format)
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Define output image path
            string savePath = "output.jpg";

            // Convert HTML to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"Image saved to: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}