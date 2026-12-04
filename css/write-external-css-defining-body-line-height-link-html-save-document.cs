// Write external CSS defining body line-height, link it in HTML, and save document.

using System;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string cssFilePath = "styles.css";
            string htmlFilePath = "output.html";

            // Create external CSS file with body line-height
            string cssContent = "body { line-height: 1.5; }";
            File.WriteAllText(cssFilePath, cssContent);

            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Get the <head> element
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head").First();

            // Create a <link> element to reference the external CSS
            var link = (Aspose.Html.HTMLElement)document.CreateElement("link");
            link.SetAttribute("rel", "stylesheet");
            link.SetAttribute("href", cssFilePath);
            head.AppendChild(link);

            // Add some sample content to the body
            var body = document.Body;
            var paragraph = (Aspose.Html.HTMLElement)document.CreateElement("p");
            paragraph.TextContent = "Hello, Aspose.HTML!";
            body.AppendChild(paragraph);

            // Save the HTML document
            var options = new Aspose.Html.Saving.HTMLSaveOptions();
            options.DocumentType = Aspose.Html.Saving.HTMLSaveOptions.HTML;
            document.Save(htmlFilePath, options);

            Console.WriteLine($"HTML document saved to '{htmlFilePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}