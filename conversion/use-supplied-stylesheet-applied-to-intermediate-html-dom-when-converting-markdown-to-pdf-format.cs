// Use a supplied stylesheet applied to the intermediate HTML DOM when converting Markdown to PDF format.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output PDF file paths
            string sourcePath = "sample.md";
            string savePath = "output.pdf";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a **markdown** document.");
            }

            // Convert Markdown to an intermediate HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare a stylesheet to be applied to the HTML DOM
            string css = "body { font-family: Arial, sans-serif; margin: 40px; }";

            // Ensure the document has a <head> element
            HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            // Create a <style> element with the CSS and append it to <head>
            HTMLStyleElement styleElement = document.CreateElement("style") as HTMLStyleElement;
            styleElement.TextContent = css;
            head.AppendChild(styleElement);

            // Set PDF save options (optional customizations)
            PdfSaveOptions options = new PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;
            options.JpegQuality = 90;

            // Convert the HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            System.Console.WriteLine("Conversion completed. PDF saved at " + savePath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}