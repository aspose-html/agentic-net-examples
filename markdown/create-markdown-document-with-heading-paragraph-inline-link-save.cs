// Create a markdown document with a heading, a paragraph containing an inline link, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            var doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = doc.Body;

            // Create <h1> heading
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.AppendChild(doc.CreateTextNode("Sample Heading"));

            // Create <p> paragraph
            var p = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");

            // Text before the link
            p.AppendChild(doc.CreateTextNode("This is a paragraph with an "));

            // Create <a> anchor
            var a = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a.SetAttribute("href", "https://example.com");
            a.AppendChild(doc.CreateTextNode("example link"));

            // Append the anchor to the paragraph
            p.AppendChild(a);

            // Text after the link
            p.AppendChild(doc.CreateTextNode("."));

            // Append heading and paragraph to body
            body.AppendChild(h1);
            body.AppendChild(p);

            // Prepare Markdown save options
            var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            mdOptions.Features = Aspose.Html.Saving.MarkdownFeatures.Link |
                                 Aspose.Html.Saving.MarkdownFeatures.AutomaticParagraph;

            // Define output path
            string outputPath = "output.md";

            // Save the document as Markdown
            doc.Save(outputPath, mdOptions);

            Console.WriteLine("Markdown document created and saved at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}