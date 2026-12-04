// Convert a Markdown file to an HTMLDocument, inject custom CSS into the head, and save the styled HTML file.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string markdownPath = "sample.md";
            string htmlOutputPath = "styled.html";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(markdownPath))
            {
                string sampleMarkdown = "# Sample Title\n\nThis is a paragraph converted from Markdown.";
                File.WriteAllText(markdownPath, sampleMarkdown, Encoding.UTF8);
            }

            // Convert Markdown file to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Ensure the document has a <head> element
            Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
            if (head == null)
            {
                head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                document.DocumentElement.AppendChild(head);
            }

            // Create a <style> element with custom CSS
            Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
            styleElement.TextContent = "body { background-color: #f0f0f0; font-family: Arial, sans-serif; }";

            // Append the style to the head
            head.AppendChild(styleElement);

            // Save the styled HTML to file
            document.Save(htmlOutputPath);

            // Output the resulting HTML to console
            Console.WriteLine(document.DocumentElement.OuterHTML);
            Console.WriteLine("Conversion completed. HTML saved at " + htmlOutputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}