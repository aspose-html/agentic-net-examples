// Convert a Markdown file to XPS with horizontal resolution set to 200 dpi and save locally through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.xps";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown document.");
            }

            // Convert Markdown to an intermediate HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure XPS save options with desired resolution
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions()
            {
                HorizontalResolution = 200,
                VerticalResolution = 200,
                BackgroundColor = System.Drawing.Color.White
            };

            // Convert the HTMLDocument to XPS
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"Markdown file '{sourcePath}' was successfully converted to XPS at '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}