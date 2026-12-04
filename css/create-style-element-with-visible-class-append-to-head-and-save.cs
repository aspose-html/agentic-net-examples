// Create a style element containing .visible { visibility: visible; }, append to head, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            // Load document from inline HTML
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create <style> element
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            // Create CSS text node
            Aspose.Html.Dom.Text cssNode = document.CreateTextNode(".visible { visibility: visible; }");
            // Append CSS to style element
            styleElement.AppendChild(cssNode);

            // Get <head> element
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                // Create <head> if it does not exist
                Aspose.Html.HTMLElement newHead = document.CreateElement("head") as Aspose.Html.HTMLElement;
                document.DocumentElement.InsertBefore(newHead, document.Body);
                head = newHead;
            }

            // Append style element to head
            head.AppendChild(styleElement);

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