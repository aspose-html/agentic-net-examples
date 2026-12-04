// Add internal CSS setting body font-size to 16px, append to head, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><head></head><body></body></html>";
            string baseUri = "about:blank";
            string outputPath = "output.html";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Create <style> element with CSS
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            Aspose.Html.Dom.Text cssNode = document.CreateTextNode("body { font-size: 16px; }");
            styleElement.AppendChild(cssNode);

            // Get or create <head> element
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                Aspose.Html.HTMLElement newHead = document.CreateElement("head") as Aspose.Html.HTMLElement;
                document.DocumentElement.InsertBefore(newHead, document.Body);
                head = newHead;
            }

            // Append the style element to head
            head.AppendChild(styleElement);

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}