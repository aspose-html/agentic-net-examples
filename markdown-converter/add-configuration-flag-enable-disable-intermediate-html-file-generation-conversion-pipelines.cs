// Add a configuration flag to enable or disable intermediate HTML file generation during conversion pipelines.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            // Configuration flag: enable or disable intermediate HTML generation
            bool generateIntermediateHtml = true;

            // Define file paths
            string markdownPath = "sample.md";
            string intermediateHtmlPath = "intermediate.html";
            string pdfOutputPath = "output.pdf";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(markdownPath))
            {
                File.WriteAllText(markdownPath, "# Sample Title\n\nThis is a **sample** markdown document.");
            }

            // Convert Markdown to HTMLDocument
            HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Optionally save the intermediate HTML file
            if (generateIntermediateHtml)
            {
                htmlDoc.Save(intermediateHtmlPath);
            }

            // Convert HTMLDocument to PDF
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, pdfOptions, pdfOutputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}