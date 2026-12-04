// Convert a Markdown file to a DOCX with custom page margins of 0.5 inches on left and right through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.md");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.docx");

            // Create a minimal Markdown file
            string markdownContent = "# Sample Document\n\nThis is a **markdown** file converted to DOCX.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown file to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DOCX save options with custom margins (0.5 inches left and right)
            DocSaveOptions options = new DocSaveOptions();

            // Page size (8.5 x 11 inches)
            Size pageSize = new Size(
                Unit.FromInches(8.5),
                Unit.FromInches(11));

            // Margins: left=0.5in, top=0in, right=0.5in, bottom=0in
            Length leftMargin = Unit.FromInches(0.5);
            Length topMargin = Unit.FromInches(0);
            Length rightMargin = Unit.FromInches(0.5);
            Length bottomMargin = Unit.FromInches(0);
            Margin margin = new Margin(leftMargin, topMargin, rightMargin, bottomMargin);

            // Create page with size and margin
            Page page = new Page(pageSize, margin);
            options.PageSetup.AnyPage = page;

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown file: {sourcePath}");
            Console.WriteLine($"DOCX output: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}