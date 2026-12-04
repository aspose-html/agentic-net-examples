// Convert supplied Markdown to PDF through an intermediate HTMLDocument with both rendering resolutions set to a supplied positive DPI value.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input markdown file path and output PDF path
            string sourcePath = "sample.md";
            string savePath = "output.pdf";

            // Desired DPI for rendering
            int dpi = 300;

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Markdown\n\nThis is a **test** document.");
            }

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Set PDF save options with specified DPI
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = dpi;
            options.VerticalResolution = dpi;

            // Convert HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}