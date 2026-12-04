// For a supplied Markdown document, create a document with a heading level 2, a paragraph containing bold Emphasis, and save.

using System;
using System.IO;
using System.Text;

public class Program
{
    public static void Main()
    {
        try
        {
            string markdown = "## Sample Heading\n\nThis is a paragraph with **bold** text.";
            var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown));
            var document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");
            var body = document.Body;

            var h2 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h2");
            var txtH2 = document.CreateTextNode("Generated Heading");
            h2.AppendChild(txtH2);

            var p = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
            var txtBold = document.CreateTextNode("Bold Text");
            strong.AppendChild(txtBold);
            p.AppendChild(strong);

            body.AppendChild(h2);
            body.AppendChild(p);

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}