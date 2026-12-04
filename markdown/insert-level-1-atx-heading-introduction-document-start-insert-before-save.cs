// Insert a level-1 ATX heading titled Introduction at the document start using SyntaxFactory.AtxHeading and InsertBefore, then save added_heading.md.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new HTML document
            var doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            // Create a level-1 heading with the title "Introduction"
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.AppendChild(doc.CreateTextNode("Introduction"));

            // Insert the heading at the start of the document body
            var firstChild = body.FirstChild;
            if (firstChild != null)
            {
                body.InsertBefore(h1, firstChild);
            }
            else
            {
                body.AppendChild(h1);
            }

            // Save the document as Markdown
            var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            doc.Save("added_heading.md", mdOptions);

            Console.WriteLine("Markdown file 'added_heading.md' created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}