// Write a Markdown file with image links and convert it to HTML preserving images via Converter.ConvertMarkdown.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "sample.md";
            string htmlPath = "output.html";

            // Markdown content with an image link
            string markdown = "# Sample Markdown\r\n\r\n![Aspose Logo](https://www.aspose.com/images/aspose-logo.png)\r\n\r\nSome additional text.";

            // Write Markdown to file
            File.WriteAllText(sourcePath, markdown);

            // Convert Markdown to HTMLDocument (preserving images)
            using (HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath))
            {
                // Save the resulting HTML
                document.Save(htmlPath);
            }

            Console.WriteLine("Conversion completed successfully.");
            Console.WriteLine($"Markdown file: {Path.GetFullPath(sourcePath)}");
            Console.WriteLine($"HTML output file: {Path.GetFullPath(htmlPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}