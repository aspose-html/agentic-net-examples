// Write a Markdown file with embedded CSS and convert to HTML using Converter.ConvertMarkdown.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "sample.md";
            string outputPath = "output.html";

            // Create a simple markdown file
            string markdownContent = "# Hello, World!\r\nThis is a **markdown** sample with a [link](https://example.com).";
            File.WriteAllText(sourcePath, markdownContent);

            // Convert markdown to HTMLDocument
            using (HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Ensure <head> exists
                HTMLHeadElement head = document.QuerySelector("head") as HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                // Add embedded CSS
                HTMLStyleElement styleElement = document.CreateElement("style") as HTMLStyleElement;
                styleElement.TextContent = "body { font-family: Arial, sans-serif; color: #333333; margin: 20px; }";
                head.AppendChild(styleElement);

                // Save the resulting HTML
                document.Save(outputPath);

                // Output the HTML to console
                Console.WriteLine(document.DocumentElement.OuterHTML);
            }

            Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}