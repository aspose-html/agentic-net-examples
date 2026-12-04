// For a supplied Markdown document, create a document with a heading level 3, a paragraph containing italic Emphasis, and save.

using System;
using System.IO;
using System.Text;

public class Program
{
    public static void Main()
    {
        try
        {
            string markdown = "### Sample Heading\n\n*Italic emphasis paragraph.*";
            byte[] bytes = Encoding.UTF8.GetBytes(markdown);
            using (var stream = new MemoryStream(bytes))
            {
                var document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine(document.DocumentElement.OuterHTML);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}