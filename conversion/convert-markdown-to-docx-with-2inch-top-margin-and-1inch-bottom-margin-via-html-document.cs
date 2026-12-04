// Convert a Markdown file to a DOCX with page setup defining 2-inch top margin and 1-inch bottom margin through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string currentDir = Directory.GetCurrentDirectory();
            string sourcePath = Path.Combine(currentDir, "sample.md");
            string savePath = Path.Combine(currentDir, "output.docx");

            // Create a minimal Markdown file
            string markdownContent = "# Sample Document\n\nThis is a **markdown** file converted to DOCX.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DOCX save options with page setup (2-inch top, 1-inch bottom margins)
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Page size (Letter: 8.5 x 11 inches)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Unit.FromInches(8.5),
                Aspose.Html.Drawing.Unit.FromInches(11));

            // Margins: left=0, top=2 inches, right=0, bottom=1 inch
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Unit.FromInches(0), // left
                Aspose.Html.Drawing.Unit.FromInches(2), // top
                Aspose.Html.Drawing.Unit.FromInches(0), // right
                Aspose.Html.Drawing.Unit.FromInches(1)  // bottom
            );

            // Create page definition
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown file: {sourcePath}");
            Console.WriteLine($"DOCX output: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}