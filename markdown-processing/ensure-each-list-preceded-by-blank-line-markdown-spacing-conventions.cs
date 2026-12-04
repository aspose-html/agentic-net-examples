// Ensure each list is preceded by a blank line to conform with Markdown spacing conventions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file for conversion
            string htmlPath = "sample.html";
            string savePath = "output.md";

            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1><p>This is a sample HTML file.</p></body></html>");
            }

            // Convert HTML file to Markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, savePath);

            string markdown = File.ReadAllText(savePath);
            Console.WriteLine("=== Markdown from file ===");
            Console.WriteLine(markdown);

            // Convert inline HTML content to Markdown using a temporary file
            string htmlContent = "<html><body><h2>Inline Content</h2><p>Paragraph inside inline HTML.</p></body></html>";
            string baseUri = "about:blank";
            string tempPath = Path.GetTempFileName();

            Aspose.Html.Saving.MarkdownSaveOptions options2 = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options2, tempPath);

            string markdown2 = File.ReadAllText(tempPath);
            File.Delete(tempPath);
            Console.WriteLine("=== Markdown from inline HTML ===");
            Console.WriteLine(markdown2);

            // Build a new HTML document using DOM API
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument();
            var body = doc.Body;

            // Add first heading
            var h1 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h1");
            h1.SetAttribute("id", "mainTitle");
            h1.AppendChild(doc.CreateTextNode("Generated Document Title"));
            body.AppendChild(h1);

            // Add second heading
            var h2 = (Aspose.Html.HTMLHeadingElement)doc.CreateElement("h2");
            h2.SetAttribute("class", "subtitle");
            h2.AppendChild(doc.CreateTextNode("Section Subtitle"));
            body.AppendChild(h2);

            // Create unordered list
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // First list item
            var li1 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a1 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a1.SetAttribute("href", "https://example.com/first");
            a1.AppendChild(doc.CreateTextNode("First Link"));
            li1.AppendChild(a1);
            ul.AppendChild(li1);

            // Second list item
            var li2 = (Aspose.Html.HTMLElement)doc.CreateElement("li");
            var a2 = (Aspose.Html.HTMLAnchorElement)doc.CreateElement("a");
            a2.SetAttribute("href", "https://example.com/second");
            a2.AppendChild(doc.CreateTextNode("Second Link"));
            li2.AppendChild(a2);
            ul.AppendChild(li2);

            // Insert the list at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the constructed HTML document
            string outputPath = "generated.html";
            doc.Save(outputPath);
            Console.WriteLine($"Generated HTML document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}