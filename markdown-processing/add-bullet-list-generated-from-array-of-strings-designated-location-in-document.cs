// Add a bullet list generated from an array of strings at a designated location in the document.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory and file path
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);
            string outputPath = Path.Combine(outputDir, "result.html");

            // Create a new HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument();
            Aspose.Html.HTMLElement body = document.Body;

            // Add a heading
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");
            Aspose.Html.Dom.Text texth1 = document.CreateTextNode("Sample Document");
            h1.AppendChild(texth1);
            body.AppendChild(h1);

            // Add a paragraph
            Aspose.Html.HTMLParagraphElement p = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            Aspose.Html.Dom.Text text = document.CreateTextNode("This is a paragraph before the list.");
            p.AppendChild(text);
            body.AppendChild(p);

            // Create a bullet list from an array of strings
            string[] items = new string[] { "First item", "Second item", "Third item" };
            Aspose.Html.HTMLElement ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");

            for (int i = 0; i < items.Length; i++)
            {
                Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                Aspose.Html.Dom.Text liText = document.CreateTextNode(items[i]);
                li.AppendChild(liText);
                ul.AppendChild(li);
            }

            // Append the list to the body
            body.AppendChild(ul);

            // Save the document
            document.Save(outputPath);
            Console.WriteLine($"HTML document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}