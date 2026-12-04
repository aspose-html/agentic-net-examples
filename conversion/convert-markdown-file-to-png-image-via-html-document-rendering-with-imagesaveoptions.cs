// Convert a Markdown file to PNG image by rendering intermediate HTMLDocument with ImageSaveOptions for PNG.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file path
            string sourcePath = "sample.md";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Title\n\nThis is a **markdown** example.";
                System.IO.File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert markdown to an HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare image save options (PNG is inferred from the output file extension)
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

            // Define output PNG file path
            string savePath = "output.png";

            // Render the HTMLDocument to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Markdown has been converted to PNG: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}