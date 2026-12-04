// Create a markdown document with three headings of levels 1, 2, 3 each followed by NewLineTrivia, then save.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define output markdown file path
            string outputPath = "output.md";

            // Create a new HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create H1 heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            Aspose.Html.Dom.Text txtH1 = doc.CreateTextNode("Heading Level 1");
            h1.AppendChild(txtH1);
            body.AppendChild(h1);

            // Create H2 heading
            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            Aspose.Html.Dom.Text txtH2 = doc.CreateTextNode("Heading Level 2");
            h2.AppendChild(txtH2);
            body.AppendChild(h2);

            // Create H3 heading
            Aspose.Html.HTMLHeadingElement h3 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h3");
            Aspose.Html.Dom.Text txtH3 = doc.CreateTextNode("Heading Level 3");
            h3.AppendChild(txtH3);
            body.AppendChild(h3);

            // Set up Markdown save options (optional features can be set here)
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();

            // Save the document as Markdown
            doc.Save(outputPath, options);

            System.Console.WriteLine("Markdown document created at: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}