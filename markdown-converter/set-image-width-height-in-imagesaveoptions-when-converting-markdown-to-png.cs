// Set image width and height in ImageSaveOptions when converting Markdown to a PNG file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal markdown file
            string sourcePath = "sample.md";
            System.IO.File.WriteAllText(sourcePath, "# Sample Title\nThis is a sample markdown content.");

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure image save options with desired dimensions
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(800, 600),               // Width = 800px, Height = 600px
                new Aspose.Html.Drawing.Margin(0)                    // No margin
            );
            options.UseAntialiasing = true;

            // Convert HTMLDocument to PNG image
            string savePath = "output.png";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Markdown has been converted to PNG successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}