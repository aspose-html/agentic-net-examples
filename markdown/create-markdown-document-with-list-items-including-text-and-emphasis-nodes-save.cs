// Create a markdown document where each list item includes a Text node and an Emphasis node, then save.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string markdown = "- Item with *emphasis* text\n- Second item with **strong** emphasis";
            byte[] bytes = Encoding.UTF8.GetBytes(markdown);
            using (var stream = new MemoryStream(bytes))
            {
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");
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