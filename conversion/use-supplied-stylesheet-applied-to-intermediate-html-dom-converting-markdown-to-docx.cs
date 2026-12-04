// Use a supplied stylesheet applied to the intermediate HTML DOM when converting Markdown to DOCX format.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare directories and file paths
            string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
            Directory.CreateDirectory(outputDir);

            string sourcePath = Path.Combine(outputDir, "document.md");
            string savePath = Path.Combine(outputDir, "document-output.docx");

            // Sample Markdown content
            string markdownContent = "# Sample Document\n\nThis is a **markdown** document converted to DOCX.";

            // Write Markdown to file
            File.WriteAllText(sourcePath, markdownContent, Encoding.UTF8);

            // Convert Markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Apply stylesheet to the HTML DOM
            HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            HTMLStyleElement styleElement = document.CreateElement("style") as HTMLStyleElement;
            styleElement.TextContent = "body { font-family: Arial, sans-serif; } h1 { color: #2E86C1; }";
            head.AppendChild(styleElement);

            // Prepare DOCX save options
            DocSaveOptions options = new DocSaveOptions();

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. DOCX saved at: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}