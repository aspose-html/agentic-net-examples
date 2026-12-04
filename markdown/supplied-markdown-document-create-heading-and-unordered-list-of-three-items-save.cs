// For a supplied Markdown document, create a document with a heading and an unordered list of three items, then save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = Path.Combine(Environment.CurrentDirectory, "sample.md");
            string outputPath = Path.Combine(Environment.CurrentDirectory, "output.html");

            // Create a minimal markdown file
            string markdownContent = "# Sample Document\n\nThis is a sample markdown file.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument doc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Create a heading element
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.AppendChild(doc.CreateTextNode("Generated Heading"));
            body.AppendChild(h1);

            // Create an unordered list
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // First list item
            Aspose.Html.HTMLElement li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li1.AppendChild(doc.CreateTextNode("Item One"));
            ul.AppendChild(li1);

            // Second list item
            Aspose.Html.HTMLElement li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li2.AppendChild(doc.CreateTextNode("Item Two"));
            ul.AppendChild(li2);

            // Third list item
            Aspose.Html.HTMLElement li3 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            li3.AppendChild(doc.CreateTextNode("Item Three"));
            ul.AppendChild(li3);

            // Insert the list at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}