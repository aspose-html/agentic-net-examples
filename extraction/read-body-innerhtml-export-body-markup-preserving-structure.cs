// Read Body.InnerHTML and export the body markup into body_content.html preserving structure.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div><p>Hello World</p></div></body></html>";

            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Extract the inner HTML of the <body> element
            string bodyContent = document.Body.InnerHTML;

            // Create a new HTML document containing only the extracted body markup
            string newHtml = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"/></head><body>" + bodyContent + "</body></html>";
            var bodyDocument = new Aspose.Html.HTMLDocument(newHtml, "about:blank");

            // Save the new document to a file
            string outputPath = "body_content.html";
            bodyDocument.Save(outputPath);

            Console.WriteLine($"Body content saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}