// Create a markdown document containing a heading and two separate unordered lists, each with three items, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Output markdown file path
            string outputPath = "output.md";

            // Create an HTML document
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();

            Aspose.Html.HTMLElement body = doc.Body;

            // Add a heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.AppendChild(doc.CreateTextNode("Sample Heading"));
            body.AppendChild(h1);

            // First unordered list with three items
            Aspose.Html.HTMLElement ul1 = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            for (int i = 1; i <= 3; i++)
            {
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                li.AppendChild(doc.CreateTextNode($"Item {i} of List 1"));
                ul1.AppendChild(li);
            }
            body.AppendChild(ul1);

            // Second unordered list with three items
            Aspose.Html.HTMLElement ul2 = (Aspose.Html.HTMLElement)doc.CreateElement("ul");
            for (int i = 1; i <= 3; i++)
            {
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                li.AppendChild(doc.CreateTextNode($"Item {i} of List 2"));
                ul2.AppendChild(li);
            }
            body.AppendChild(ul2);

            // Convert the HTML document to Markdown and save
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(doc, mdOptions, outputPath);

            Console.WriteLine("Markdown document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}