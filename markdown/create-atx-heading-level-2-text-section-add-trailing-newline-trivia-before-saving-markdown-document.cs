// For a supplied Markdown document, create an ATX heading level 2 with text "Section" and add trailing NewLineTrivia before saving.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputPath = "output.md";

            // Create a new HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create <h2> element
            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            // Create text node for heading
            Aspose.Html.Dom.Text headingText = doc.CreateTextNode("Section");
            // Append text to heading
            h2.AppendChild(headingText);
            // Append heading to body
            body.AppendChild(h2);

            // Add trailing newline as a text node
            Aspose.Html.Dom.Text newline = doc.CreateTextNode("\n");
            body.AppendChild(newline);

            // Save as Markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            doc.Save(outputPath, options);

            Console.WriteLine("Markdown file saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}