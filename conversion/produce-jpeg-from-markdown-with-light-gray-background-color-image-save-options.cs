// Produce a JPEG from Markdown while applying a light gray background color through ImageSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output JPEG file paths
            string sourcePath = "sample.md";
            string savePath = "output.jpg";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Title\n\nThis is a **sample** markdown document.";
                System.IO.File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure image save options for JPEG with light gray background
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.UseAntialiasing = true;
            options.BackgroundColor = System.Drawing.Color.LightGray;

            // Convert HTMLDocument to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. JPEG saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}