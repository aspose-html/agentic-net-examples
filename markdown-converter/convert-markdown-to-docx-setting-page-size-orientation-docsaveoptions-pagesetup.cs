// Convert Markdown to DOCX while setting page size and orientation via DocSaveOptions PageSetup.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Title\n\nThis is a sample markdown converted to DOCX.";

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdown);

            // Prepare DOCX save options with custom page setup (A4 landscape)
            Aspose.Html.Saving.DocSaveOptions saveOptions = new Aspose.Html.Saving.DocSaveOptions();

            // Page size (width, height) in points (842 x 595 = A4 landscape)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(842, 595);
            // Uniform margin (left, top, right, bottom)
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            // Create page definition
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            // Assign to any page
            saveOptions.PageSetup.AnyPage = page;

            // Output DOCX file path
            string outputPath = "output.docx";

            // Convert HTML to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, saveOptions, outputPath);

            System.Console.WriteLine("Markdown successfully converted to DOCX at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}