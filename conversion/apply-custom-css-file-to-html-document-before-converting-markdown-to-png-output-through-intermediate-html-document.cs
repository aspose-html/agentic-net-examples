// Apply a custom CSS file to the HTMLDocument before converting the Markdown to PNG output through an intermediate HTMLDocument.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "sample.md";
            string cssPath = "custom.css";
            string outputPath = "output.png";

            // Create sample markdown file if it does not exist
            if (!File.Exists(sourcePath))
            {
                string markdownContent = "# Hello World\nThis is a sample markdown document.";
                File.WriteAllText(sourcePath, markdownContent);
            }

            // Create custom CSS file if it does not exist
            if (!File.Exists(cssPath))
            {
                string cssContent = "body { background-color: #f0f0f0; font-family: Arial, sans-serif; } h1 { color: #336699; }";
                File.WriteAllText(cssPath, cssContent);
            }

            // Convert Markdown to HTMLDocument
            using (HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Ensure <head> element exists
                HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                // Read CSS content and inject into <style> element
                string cssContent = File.ReadAllText(cssPath);
                HTMLStyleElement styleElement = document.CreateElement("style") as HTMLStyleElement;
                styleElement.TextContent = cssContent;
                head.AppendChild(styleElement);

                // Prepare image save options for PNG
                ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

                // Convert HTMLDocument to PNG
                Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            }

            Console.WriteLine("Conversion completed. PNG saved at " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}