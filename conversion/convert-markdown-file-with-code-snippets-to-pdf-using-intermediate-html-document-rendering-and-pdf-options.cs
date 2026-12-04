// Convert a Markdown file with code snippets to PDF using intermediate HTMLDocument rendering and PDF options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input markdown file path
            string sourcePath = "sample.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Sample Document\n\n```csharp\nConsole.WriteLine(\"Hello, Aspose!\");\n```\n";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Define output PDF file path
            string savePath = "output.pdf";

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            options.JpegQuality = 90;

            // Convert HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Markdown has been successfully converted to PDF.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}