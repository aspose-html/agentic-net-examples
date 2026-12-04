// Build an UnorderedList with three UnorderedListItem nodes using "-" marker and save the markdown.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Title\n\nThis is a **markdown** example.\n\n- Item 1\n- Item 2\n";

            // Convert markdown to HTMLDocument
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                // baseUri required; using a dummy URI
                var document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Ensure <head> exists
                var head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                // Add a style element
                var style = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                style.TextContent = "body { font-family: Arial; } h1 { color: teal; }";
                head.AppendChild(style);

                // Add a list to the body
                var body = document.Body;
                var ul = document.CreateElement("ul") as Aspose.Html.HTMLElement;
                string[] items = { "First", "Second", "Third" };
                foreach (var item in items)
                {
                    var li = document.CreateElement("li") as Aspose.Html.HTMLElement;
                    var textNode = document.CreateTextNode(item);
                    li.AppendChild(textNode);
                    ul.AppendChild(li);
                }
                body.AppendChild(ul);

                // Save the result
                string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
                document.Save(outputPath);

                // Output to console
                Console.WriteLine(document.DocumentElement.OuterHTML);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}