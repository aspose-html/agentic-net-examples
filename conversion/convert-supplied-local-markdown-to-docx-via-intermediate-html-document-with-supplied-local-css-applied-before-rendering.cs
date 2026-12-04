// Convert supplied local Markdown to DOCX through an intermediate HTMLDocument with supplied local CSS applied before rendering.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare output directory
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            // Create sample Markdown file
            string sourcePath = Path.Combine(outputDir, "document.md");
            string markdownContent = "# Sample Title\n\nThis is a **markdown** document.";
            File.WriteAllText(sourcePath, markdownContent);

            // CSS to be applied
            string cssContent = "body { font-family: Arial; } h1 { color: blue; }";

            // Output DOCX path
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Convert Markdown to HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Ensure <head> exists
                Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                // Add CSS style element
                Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                styleElement.TextContent = cssContent;
                head.AppendChild(styleElement);

                // Convert HTMLDocument to DOCX
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine("Conversion completed. DOCX saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}