// Convert a Markdown file containing tables to PDF via intermediate HTMLDocument and Converter.ConvertHTML with PDF settings.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file and output PDF file paths
            string sourcePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.md");
            string savePath = Path.Combine(Directory.GetCurrentDirectory(), "output.pdf");

            // Create a minimal markdown file with a table if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = @"# Sample Table

| Header 1 | Header 2 |
|----------|----------|
| Cell 1   | Cell 2   |
| Cell 3   | Cell 4   |";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;
            options.JpegQuality = 90;

            // Convert HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"PDF successfully created at: {savePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}