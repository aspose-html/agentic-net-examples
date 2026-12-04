// Load a markdown file, add a new unordered list before the first heading and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Heading\nSome sample text.");
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get the body element
            HTMLElement body = document.Body;

            // Create an unordered list with two items
            HTMLElement ul = (HTMLElement)document.CreateElement("ul");

            HTMLElement li1 = (HTMLElement)document.CreateElement("li");
            li1.AppendChild(document.CreateTextNode("First item"));
            ul.AppendChild(li1);

            HTMLElement li2 = (HTMLElement)document.CreateElement("li");
            li2.AppendChild(document.CreateTextNode("Second item"));
            ul.AppendChild(li2);

            // Find the first heading element
            HTMLElement firstHeading = document.QuerySelector("h1, h2, h3, h4, h5, h6") as HTMLElement;

            // Insert the list before the first heading, or append if no heading found
            if (firstHeading != null)
                body.InsertBefore(ul, firstHeading);
            else
                body.AppendChild(ul);

            // Convert the modified HTML back to markdown and save
            Aspose.Html.Converters.Converter.ConvertHTML(document, new MarkdownSaveOptions(), outputPath);

            Console.WriteLine("Conversion completed. Modified markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}