// Create a markdown document where each list item includes a Text node and an InlineImage node, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string code = "- Item 1 ![Image1](https://example.com/image1.jpg)\n- Item 2 ![Image2](https://example.com/image2.jpg)";
            System.IO.File.WriteAllText(sourcePath, code);

            var document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            string savePath = "output.jpg";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine("Markdown created and converted to image successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}