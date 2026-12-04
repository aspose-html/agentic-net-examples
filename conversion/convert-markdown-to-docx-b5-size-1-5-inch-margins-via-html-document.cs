// Convert a Markdown file to a DOCX with size set to B5 and margins set to 1.5 inches through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.md";
            string savePath = "output.docx";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Document\n\nThis is a **markdown** file converted to DOCX.";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert Markdown file to an intermediate HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DOCX save options with B5 page size and 1.5 inch margins
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // B5 size: 6.929 inches (width) x 9.8425 inches (height)
            Aspose.Html.Drawing.Length width = Aspose.Html.Drawing.Length.FromInches(6.929f);
            Aspose.Html.Drawing.Length height = Aspose.Html.Drawing.Length.FromInches(9.8425f);
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(width, height);

            // Margins: 1.5 inches on all sides
            Aspose.Html.Drawing.Length marginLength = Aspose.Html.Drawing.Length.FromInches(1.5f);
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(marginLength, marginLength, marginLength, marginLength);

            // Combine size and margin into a page definition
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert the HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully. DOCX saved to: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}