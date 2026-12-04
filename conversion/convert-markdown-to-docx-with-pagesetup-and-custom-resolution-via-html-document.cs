// Convert a Markdown file to a DOCX applying both PageSetup and custom resolution settings through an intermediate HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string outputDir = Directory.GetCurrentDirectory();
            string sourcePath = Path.Combine(outputDir, "sample.md");
            string savePath = Path.Combine(outputDir, "output.docx");

            // Create a minimal Markdown file
            string markdownContent = "# Sample Document\n\nThis is a **markdown** document.";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DocSaveOptions with page setup and resolution
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // Page size (A4) and margin (1 inch)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.27),
                Aspose.Html.Drawing.Length.FromInches(11.69));
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(
                Aspose.Html.Drawing.Length.FromInches(1));
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Custom resolution settings
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine("Output file: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}