// Convert a Markdown file to JPEG image by rendering intermediate HTMLDocument with default ImageSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.md";
            string savePath = "output.jpg";

            // Markdown content to be written
            string code = "# Hello World\nThis is a **markdown** sample.";

            // Write Markdown content to file
            System.IO.File.WriteAllText(sourcePath, code);

            // Convert Markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Create ImageSaveOptions for JPEG format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);

            // Convert HTMLDocument to JPEG image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. Image saved to " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}