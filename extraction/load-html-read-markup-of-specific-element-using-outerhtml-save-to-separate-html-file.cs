// Load HTML, read markup of a specific element using OuterHTML and save it to a separate HTML file.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a target element
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <div id='target'><p>Hello, World!</p></div>
                        <div>Other content</div>
                    </body>
                </html>";

            // Load HTML from the string (inline content)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Find the element with id 'target'
                Aspose.Html.Dom.Element targetElement = document.GetElementById("target");
                if (targetElement == null)
                {
                    Console.WriteLine("Target element not found.");
                    return;
                }

                // Get the outer HTML of the target element
                string outerHtml = targetElement.OuterHTML;

                // Save the outer HTML to a separate file
                string outputPath = "target_element.html";
                File.WriteAllText(outputPath, outerHtml);
                Console.WriteLine($"Outer HTML saved to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}