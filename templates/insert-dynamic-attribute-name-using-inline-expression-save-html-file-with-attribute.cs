// Insert a dynamic attribute name using an inline expression and save the HTML file with the attribute.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a paragraph element
            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");

            // Dynamic attribute name using inline expression
            string dynamicAttributeName = $"data-{DateTime.Now:yyyyMMdd}";
            paragraph.SetAttribute(dynamicAttributeName, "dynamic value");

            // Add text to paragraph
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("Hello, world!");
            paragraph.AppendChild(textNode);

            // Append paragraph to body
            body.AppendChild(paragraph);

            // Save the document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}