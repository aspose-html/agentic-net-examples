// Convert a Markdown file to a DOCX with custom CSS that changes heading fonts to Arial through an intermediate HTMLDocument.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            string sourcePath = Path.Combine(outputDir, "sample.md");
            string markdownContent = "# Sample Heading\n\nThis is a sample markdown document.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Ensure <head> element exists
            Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            // Add custom CSS to change heading fonts to Arial
            Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
            styleElement.TextContent = "h1, h2, h3, h4, h5, h6 { font-family: Arial; }";
            head.AppendChild(styleElement);

            // Save as DOCX
            string savePath = Path.Combine(outputDir, "sample.docx");
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. DOCX saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}