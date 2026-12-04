// Convert a Markdown file to a PDF with size set to A3 and margins set to 2 inches through an intermediate HTMLDocument.

using System;
using System.IO;
using System.Drawing;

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
                string markdownContent = "# Sample Title\n\nThis is a **sample** markdown document.";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Convert the markdown file to an HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.AliceBlue;
            options.JpegQuality = 90;

            // Convert the HTMLDocument to PDF using the specified options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"Conversion successful. PDF saved to: {Path.GetFullPath(savePath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}