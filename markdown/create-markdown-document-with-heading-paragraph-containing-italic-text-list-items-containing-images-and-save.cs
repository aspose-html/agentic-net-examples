// Create a markdown document with a heading, a paragraph containing italic text, a list with items containing images, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string markdown = "# Sample Heading\n\nThis is a *italic* paragraph.\n\n- ![Image1](https://example.com/image1.png)\n- ![Image2](https://example.com/image2.png)\n";
            File.WriteAllText(sourcePath, markdown);

            var document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
            string outputPath = "output.jpg";
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. Image saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}