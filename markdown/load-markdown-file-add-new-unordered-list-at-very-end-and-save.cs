// Load a markdown file, add a new unordered list at the very end of the document and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Input markdown file path
            string inputPath = "sample.md";
            // Ensure the markdown file exists
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Markdown\n\nThis is a sample markdown file.");
            }

            // Convert markdown to HTMLDocument
            using (FileStream mdStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");

                // Create an unordered list
                HTMLElement ul = (HTMLElement)document.CreateElement("ul");

                // First list item
                HTMLElement li1 = (HTMLElement)document.CreateElement("li");
                li1.AppendChild(document.CreateTextNode("First item"));
                ul.AppendChild(li1);

                // Second list item
                HTMLElement li2 = (HTMLElement)document.CreateElement("li");
                li2.AppendChild(document.CreateTextNode("Second item"));
                ul.AppendChild(li2);

                // Append the list to the end of the body
                document.Body.AppendChild(ul);

                // Save the modified document as HTML
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}