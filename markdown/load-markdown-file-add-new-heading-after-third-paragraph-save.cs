// Load a markdown file, add a new heading after the third paragraph and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.md";
            string outputPath = "modified.md";

            // Ensure the input markdown file exists
            if (!File.Exists(inputPath))
            {
                string sampleContent = @"# Sample Document

First paragraph.

Second paragraph.

Third paragraph.

Fourth paragraph.";
                File.WriteAllText(inputPath, sampleContent);
            }

            // Load markdown and convert to HTMLDocument
            using (var stream = new MemoryStream(File.ReadAllBytes(inputPath)))
            {
                // Base URI can be a dummy value
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Get the body element
                Aspose.Html.HTMLElement body = document.Body;

                // Get all paragraph elements
                Aspose.Html.Collections.HTMLCollection paragraphs = body.GetElementsByTagName("p");

                // Ensure there are at least three paragraphs
                if (paragraphs.Length >= 3)
                {
                    // Get the third paragraph (zero‑based index)
                    Aspose.Html.Dom.Node thirdParagraph = paragraphs[2];

                    // Create a new heading element
                    Aspose.Html.HTMLHeadingElement newHeading = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h2");
                    Aspose.Html.Dom.Text headingText = document.CreateTextNode("Inserted Heading");
                    newHeading.AppendChild(headingText);

                    // Insert the heading after the third paragraph
                    Aspose.Html.Dom.Node nextSibling = thirdParagraph.NextSibling;
                    if (nextSibling != null)
                    {
                        body.InsertBefore(newHeading, nextSibling);
                    }
                    else
                    {
                        body.AppendChild(newHeading);
                    }

                    // Save the modified document back to markdown
                    Aspose.Html.Saving.MarkdownSaveOptions saveOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                    document.Save(outputPath, saveOptions);

                    Console.WriteLine("Markdown file updated and saved to: " + outputPath);
                }
                else
                {
                    Console.WriteLine("The document does not contain at least three paragraphs.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}