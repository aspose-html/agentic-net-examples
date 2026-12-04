// Remove a heading node from a loaded markdown document using RemoveChild and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "# Sample Heading\n\nThis is a paragraph.");
            }

            // Load markdown and convert to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Get all heading elements (e.g., h1)
            Aspose.Html.Collections.HTMLCollection headings = document.GetElementsByTagName("h1");

            // Iterate backwards and remove each heading
            for (int i = headings.Length - 1; i >= 0; i--)
            {
                Aspose.Html.HTMLElement heading = (Aspose.Html.HTMLElement)headings[i];
                if (heading.ParentNode != null)
                {
                    heading.ParentNode.RemoveChild(heading);
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}