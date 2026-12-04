// Load a Markdown file, convert to HTMLDocument, and convert it to PNG using ImageSaveOptions with ImageFormat.Png through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string markdownContent = "# Hello World\nThis is a sample markdown.";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            string outputPath = "output.png";
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}