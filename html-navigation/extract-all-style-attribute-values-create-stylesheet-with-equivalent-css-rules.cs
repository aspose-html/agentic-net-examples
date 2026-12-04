// Extract all style attribute values and create a stylesheet file containing equivalent CSS rules.

using System;
using System.Text;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with inline style attributes
            string htmlContent = @"
                <html>
                    <head></head>
                    <body>
                        <div style=""color:red; background:#fff;"">Div with style</div>
                        <p id=""para1"" style=""font-size:14px; margin:5px;"">Paragraph with style</p>
                        <span class=""highlight"" style=""border:1px solid black;"">Span with style</span>
                    </body>
                </html>";

            // Load the HTML document from the string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all elements that have a style attribute
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("[style]");

            var cssBuilder = new StringBuilder();
            int index = 0;

            foreach (HTMLElement element in elements)
            {
                string styleValue = element.GetAttribute("style");
                if (string.IsNullOrWhiteSpace(styleValue))
                    continue;

                string selector;

                if (element.HasAttribute("id"))
                {
                    selector = "#" + element.GetAttribute("id");
                }
                else if (element.HasAttribute("class"))
                {
                    // Use the first class name for the selector
                    string classAttr = element.GetAttribute("class");
                    string firstClass = classAttr.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0];
                    selector = "." + firstClass;
                }
                else
                {
                    // Fallback selector using tag name and an index to ensure uniqueness
                    selector = element.TagName.ToLower() + "_" + index;
                }

                cssBuilder.AppendLine($"{selector} {{ {styleValue} }}");
                index++;
            }

            // Write the extracted CSS rules to an external stylesheet file
            string cssFilePath = "extracted-styles.css";
            File.WriteAllText(cssFilePath, cssBuilder.ToString());

            Console.WriteLine($"Extracted CSS has been saved to '{cssFilePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}