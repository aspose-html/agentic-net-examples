// Convert a Markdown file to a PDF applying a custom CSS stylesheet to the intermediate HTMLDocument.

using System;
using System.IO;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string sourcePath = "sample.md";
            string cssPath = "style.css";
            string outputPath = "output.pdf";

            // Create sample markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Markdown\n\nThis is a **sample** markdown document.");
            }

            // Create sample CSS file if it does not exist
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial, sans-serif; color: #333333; }");
            }

            // Convert Markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Load CSS content
            string cssContent = File.ReadAllText(cssPath);

            // Ensure <head> element exists
            Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            // Create <style> element with CSS
            Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
            styleElement.TextContent = cssContent;
            head.AppendChild(styleElement);

            // Set PDF save options (optional customizations)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;
            options.JpegQuality = 90;

            // Convert HTMLDocument to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("Conversion completed. PDF saved at " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}