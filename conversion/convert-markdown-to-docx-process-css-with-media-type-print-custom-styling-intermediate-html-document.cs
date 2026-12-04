// Convert a Markdown file to a DOCX while processing CSS through Css.MediaType set to Print for custom styling through an intermediate HTMLDocument.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "document.md";
            string savePath = "document-output.docx";

            // Create a sample Markdown file
            string markdownContent = "# Sample Document\n\nThis is a **markdown** file with custom styling.";
            File.WriteAllText(sourcePath, markdownContent, Encoding.UTF8);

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

                // Add custom CSS
                Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                styleElement.TextContent = "body { font-family: Arial, sans-serif; color: #333333; }";
                head.AppendChild(styleElement);

                // Prepare DOCX save options with CSS media type set to Print
                Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;

                // Convert HTMLDocument to DOCX
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            }

            Console.WriteLine("Conversion completed. DOCX saved at " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}