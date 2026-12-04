// Load a markdown file, traverse to the first paragraph, clear its children, add new Text "Rewritten paragraph", and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "# Sample Title\n\nOriginal paragraph content.\n\nSecond paragraph.");
            }

            // Convert markdown to an HTML document
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Locate the first paragraph element
            Aspose.Html.HTMLElement paragraph = (Aspose.Html.HTMLElement)document.QuerySelector("p");
            if (paragraph != null)
            {
                // Remove all existing child nodes
                while (paragraph.FirstChild != null)
                {
                    paragraph.RemoveChild(paragraph.FirstChild);
                }

                // Create a new text node and append it
                Aspose.Html.Dom.Text newText = document.CreateTextNode("Rewritten paragraph");
                paragraph.AppendChild(newText);
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}