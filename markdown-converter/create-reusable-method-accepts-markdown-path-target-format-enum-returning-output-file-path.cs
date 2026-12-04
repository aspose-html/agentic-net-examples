// Create a reusable method that accepts a Markdown path and target format enum, returning the output file path.

using System;
using System.IO;

namespace AsposeHtmlMarkdownConverter
{
    enum TargetFormat
    {
        Html,
        Pdf
    }

    class Program
    {
        static void Main()
        {
            try
            {
                // Prepare a sample markdown file
                string markdownPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.md");
                if (!File.Exists(markdownPath))
                {
                    File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a **markdown** example.");
                }

                // Convert to HTML
                string htmlOutput = ConvertMarkdown(markdownPath, TargetFormat.Html);
                Console.WriteLine($"HTML output saved to: {htmlOutput}");

                // Convert to PDF
                string pdfOutput = ConvertMarkdown(markdownPath, TargetFormat.Pdf);
                Console.WriteLine($"PDF output saved to: {pdfOutput}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static string ConvertMarkdown(string markdownPath, TargetFormat format)
        {
            if (string.IsNullOrEmpty(markdownPath))
                throw new ArgumentException("Markdown path must be provided.", nameof(markdownPath));

            if (!File.Exists(markdownPath))
                throw new FileNotFoundException("Markdown file not found.", markdownPath);

            switch (format)
            {
                case TargetFormat.Html:
                    {
                        string htmlPath = Path.ChangeExtension(markdownPath, ".html");
                        Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath, htmlPath);
                        return htmlPath;
                    }
                case TargetFormat.Pdf:
                    {
                        // First convert markdown to temporary HTML
                        string tempHtmlPath = Path.ChangeExtension(markdownPath, ".temp.html");
                        Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath, tempHtmlPath);

                        // Then convert HTML to PDF
                        string pdfPath = Path.ChangeExtension(markdownPath, ".pdf");
                        var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertHTML(tempHtmlPath, pdfOptions, pdfPath);

                        // Clean up temporary HTML file
                        if (File.Exists(tempHtmlPath))
                            File.Delete(tempHtmlPath);

                        return pdfPath;
                    }
                default:
                    throw new ArgumentOutOfRangeException(nameof(format), "Unsupported target format.");
            }
        }
    }
}