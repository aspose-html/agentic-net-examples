// Convert a Markdown file to a PDF while applying a supplied stylesheet applied to the intermediate HTML DOM for fonts.

using System;

class Program
{
    static void Main()
    {
        string sourcePath = "sample.md";
        string savePath = "output.pdf";
        string stylesheet = "body { font-family: 'Arial', sans-serif; }";

        try
        {
            // Create a minimal markdown file if it does not exist
            System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown.");

            // Convert Markdown to HTMLDocument
            var document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Apply the stylesheet to the HTML DOM
            var head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }
            var styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
            styleElement.TextContent = stylesheet;
            head.AppendChild(styleElement);

            // Convert the HTMLDocument to PDF
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. PDF saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}