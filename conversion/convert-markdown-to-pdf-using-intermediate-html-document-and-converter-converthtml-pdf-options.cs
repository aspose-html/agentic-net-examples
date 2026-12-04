// Convert a Markdown file to PDF by creating an intermediate HTMLDocument and calling Converter.ConvertHTML with PDF options.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input markdown file path
            string sourcePath = "sample.md";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "# Sample Title\n\nThis is a sample markdown document.");
            }

            // Define output PDF file path
            string savePath = "output.pdf";

            // Convert Markdown to an intermediate HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Configure PDF save options
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;
            options.JpegQuality = 90;

            // Convert the HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("PDF successfully saved to: " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}