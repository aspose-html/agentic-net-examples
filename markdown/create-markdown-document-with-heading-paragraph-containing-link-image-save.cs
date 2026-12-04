// Create a markdown document with a heading, a paragraph containing a link and an image, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string markdown = "# Sample Heading\n\nThis is a paragraph with a [link](https://example.com) and an image ![Alt text](https://example.com/image.png)";
            File.WriteAllText(sourcePath, markdown);

            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}