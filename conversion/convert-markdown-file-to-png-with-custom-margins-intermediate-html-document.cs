// Convert a Markdown file to PNG with custom margins set via ImageSaveOptions.PageSetup and store through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input markdown file and create a sample if it does not exist
            string sourcePath = "sample.md";
            if (!File.Exists(sourcePath))
            {
                string sampleMarkdown = "# Sample Title\n\nThis is a **markdown** document.";
                File.WriteAllText(sourcePath, sampleMarkdown);
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure image save options with custom page size and margins
            ImageSaveOptions options = new ImageSaveOptions();
            // Set page size (e.g., 800x600 pixels) and uniform margin of 0.5 inches
            options.PageSetup.AnyPage = new Page(
                new Size(800, 600),
                new Margin(Unit.FromInches(0.5f))
            );

            // Define output PNG path
            string savePath = "output.png";

            // Convert HTMLDocument to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}