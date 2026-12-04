// Convert a Markdown file to a DOCX with size set to A5 and custom top margin using PageSetup through an intermediate HTMLDocument.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a sample markdown file
            string sourcePath = "sample.md";
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown content.");
            }

            // Define output DOCX path
            string outputPath = "output.docx";

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Prepare DOCX save options with A5 size and custom top margin
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            // A5 size in points (approx 420 x 595)
            Aspose.Html.Drawing.Size pageSize = new Aspose.Html.Drawing.Size(420, 595);

            // Margin: left=40, top=50, right=40, bottom=40 (points)
            Aspose.Html.Drawing.Margin pageMargin = new Aspose.Html.Drawing.Margin(40, 50, 40, 40);

            // Create page definition
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);

            // Apply page setup to any page
            options.PageSetup.AnyPage = page;

            // Convert HTMLDocument to DOCX
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);

            System.Console.WriteLine("Conversion completed successfully. Output file: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}