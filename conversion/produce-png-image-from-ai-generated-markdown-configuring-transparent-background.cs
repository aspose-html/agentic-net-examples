// Produce a PNG image from AI-generated Markdown, configuring ImageSaveOptions with a transparent background.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Saving;
using Aspose.Html.Converters;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Hello World\n\nThis is a **sample** markdown converted to PNG.";

            // Convert markdown to HTMLDocument
            using (var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                var htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Configure image save options with transparent background
                var imageOptions = new ImageSaveOptions();
                imageOptions.Format = ImageFormat.Png;
                imageOptions.BackgroundColor = System.Drawing.Color.Transparent;

                // Output PNG file path
                string outputPath = "output.png";

                // Convert HTML to PNG
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, imageOptions, outputPath);

                Console.WriteLine($"PNG image saved to: {Path.GetFullPath(outputPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}