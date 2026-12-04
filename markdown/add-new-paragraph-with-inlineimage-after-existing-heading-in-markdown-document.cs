// For a supplied Markdown document, add a new paragraph containing an InlineImage after an existing heading, then save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Heading\n\nThis is a sample markdown document.";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Find the first heading (h1) element
            HTMLCollection headings = document.GetElementsByTagName("h1");
            if (headings.Length > 0)
            {
                // Create the image element
                Element img = document.CreateElement("img");
                img.SetAttribute("src", "https://docs.aspose.com/html/images/aspose-html-for-net.png");
                img.SetAttribute("alt", "Aspose.HTML for .NET Product Logo");
                img.SetAttribute("width", "128");
                img.SetAttribute("height", "128");

                // Create a new paragraph and append the image
                Element paragraph = document.CreateElement("p");
                paragraph.AppendChild(img);

                // Insert the new paragraph after the heading
                Node headingNode = headings[0];
                headingNode.ParentNode.InsertBefore(paragraph, headingNode.NextSibling);
            }

            // Save the modified document
            HTMLSaveOptions saveOptions = new HTMLSaveOptions();
            document.Save(outputPath, saveOptions);

            Console.WriteLine("Markdown processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}