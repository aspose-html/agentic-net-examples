// Create a markdown document with a heading, a paragraph containing both bold and italic Emphasis nodes, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";

            // Create an HTML document
            var document = new Aspose.Html.HTMLDocument();
            var body = document.Body;

            // Add heading
            var h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");
            var txtH1 = document.CreateTextNode("Sample Heading");
            h1.AppendChild(txtH1);
            body.AppendChild(h1);

            // Add paragraph with bold and italic emphasis
            var p = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            p.AppendChild(document.CreateTextNode("This is a "));

            var strong = (Aspose.Html.HTMLElement)document.CreateElement("strong");
            strong.AppendChild(document.CreateTextNode("bold"));
            p.AppendChild(strong);

            p.AppendChild(document.CreateTextNode(" and "));

            var em = (Aspose.Html.HTMLElement)document.CreateElement("em");
            em.AppendChild(document.CreateTextNode("italic"));
            p.AppendChild(em);

            p.AppendChild(document.CreateTextNode(" text."));
            body.AppendChild(p);

            // Convert HTML to Markdown and save
            var markdownOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, markdownOptions, outputPath);

            Console.WriteLine("Markdown document saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}