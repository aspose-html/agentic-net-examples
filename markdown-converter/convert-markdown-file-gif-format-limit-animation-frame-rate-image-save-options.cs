// Convert a Markdown file to GIF format while limiting the animation frame rate using ImageSaveOptions.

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
            // Define input and output paths
            string sourcePath = "sample.md";
            string outputPath = "output.gif";

            // Create a minimal markdown file
            string markdownContent = "# Sample Markdown\n\nThis is a sample markdown file.\n\n![Placeholder Image](https://via.placeholder.com/150)";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set image save options for GIF format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Gif);
            // Note: Frame rate control for GIF animation is not exposed in the current API.

            // Convert HTMLDocument to GIF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Markdown has been successfully converted to GIF: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}