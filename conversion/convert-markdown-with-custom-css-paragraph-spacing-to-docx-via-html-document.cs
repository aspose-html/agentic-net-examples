// Convert a Markdown file with custom CSS that changes paragraph spacing to a DOCX document through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define paths
            string sourcePath = "document.md";
            string savePath = "document-output.docx";

            // Create a sample Markdown file
            string markdownContent = "# Sample Document\n\nThis is a paragraph.\n\nAnother paragraph.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Add custom CSS to change paragraph spacing
                Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                styleElement.TextContent = "p { margin-top: 20px; margin-bottom: 20px; }";
                head.AppendChild(styleElement);

                // Prepare DOCX save options
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

                // Convert HTMLDocument to DOCX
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