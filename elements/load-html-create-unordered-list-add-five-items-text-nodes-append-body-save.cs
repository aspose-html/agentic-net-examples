// Load HTML, create an unordered list, add five items with text nodes, append to body, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
            string baseUri = "about:blank";

            // Load HTML document from inline content
            var doc = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            var body = doc.Body;

            // Create unordered list
            var ul = (Aspose.Html.HTMLElement)doc.CreateElement("ul");

            // Add five list items
            for (int i = 1; i <= 5; i++)
            {
                var li = (Aspose.Html.HTMLElement)doc.CreateElement("li");
                var text = doc.CreateTextNode($"Item {i}");
                li.AppendChild(text);
                ul.AppendChild(li);
            }

            // Insert the list at the beginning of the body
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the modified document
            string outputPath = "output.html";
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}