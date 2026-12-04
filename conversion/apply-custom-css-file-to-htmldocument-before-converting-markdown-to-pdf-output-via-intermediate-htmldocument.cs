// Apply a custom CSS file to the HTMLDocument before converting the Markdown to PDF output through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "sample.md";
            string cssPath = "custom.css";
            string savePath = "output.pdf";

            // Create sample markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string sampleMarkdown = "# Hello World\nThis is a sample markdown document.";
                File.WriteAllText(sourcePath, sampleMarkdown);
            }

            // Create sample CSS file if it does not exist
            if (!File.Exists(cssPath))
            {
                string sampleCss = "body { font-family: Arial, sans-serif; color: #333333; }";
                File.WriteAllText(cssPath, sampleCss);
            }

            // Convert Markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Load CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Ensure <head> element exists
            HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            // Create <style> element with custom CSS
            HTMLStyleElement styleElement = document.CreateElement("style") as HTMLStyleElement;
            styleElement.TextContent = cssContent;
            head.AppendChild(styleElement);

            // Set PDF save options (optional customizations)
            PdfSaveOptions options = new PdfSaveOptions();
            // Example: set background color and JPEG quality
            options.BackgroundColor = System.Drawing.Color.White;
            options.JpegQuality = 90;

            // Convert HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine("Conversion completed. PDF saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}