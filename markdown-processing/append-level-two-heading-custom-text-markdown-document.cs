// Append a new level‑two heading with custom text at the end of the Markdown document.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output markdown file paths
            string inputPath = "sample.md";
            string outputPath = "output.md";

            // Create a minimal sample markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleContent = "# Sample Title\n\nThis is a sample markdown document.";
                File.WriteAllText(inputPath, sampleContent, Encoding.UTF8);
            }

            // Convert the markdown file to an HTMLDocument
            Aspose.Html.HTMLDocument document;
            using (FileStream mdStream = File.OpenRead(inputPath))
            {
                document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank");
            }

            // Append a new level‑two heading at the end of the document
            Aspose.Html.HTMLElement body = document.Body;
            Aspose.Html.HTMLHeadingElement h2 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h2");
            Aspose.Html.Dom.Text txtH2 = document.CreateTextNode("Custom Level‑Two Heading");
            h2.AppendChild(txtH2);
            body.AppendChild(h2);

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            document.Save(outputPath, mdOptions);

            Console.WriteLine("Markdown document updated and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}