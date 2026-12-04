// Convert a Markdown file to a PDF with JpegQuality set to 50 for lower image quality through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.pdf";

            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Title\n\nThis is a **markdown** document with an image.\n\n![Sample Image](https://via.placeholder.com/150)";
                File.WriteAllText(sourcePath, markdownContent);
            }

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.JpegQuality = 50;
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}