// Load HTML, create a footer div, set class attribute, add TextContent, append to end of body, and save.

using System;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";

            // Load HTML from string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create footer div
            Aspose.Html.Dom.Element footerDiv = document.CreateElement("div");
            footerDiv.ClassName = "footer";

            // Add text to footer
            Aspose.Html.Dom.Text footerText = document.CreateTextNode("This is the footer.");
            footerDiv.AppendChild(footerText);

            // Append footer to the end of the body
            document.Body.AppendChild(footerDiv);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}