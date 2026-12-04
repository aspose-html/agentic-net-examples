// Apply a linear gradient background to all sections selected via CSS selector ".section".

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with sections
            string htmlContent = "<!DOCTYPE html><html><head></head><body>" +
                                 "<div class=\"section\">Section 1</div>" +
                                 "<div class=\"section\">Section 2</div>" +
                                 "</body></html>";

            // Load HTML from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <style> element
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");

            // CSS for linear gradient background on .section
            string css = ".section { background: linear-gradient(to right, red, blue); }";

            // Add CSS text to the style element
            Aspose.Html.Dom.Text textNode = document.CreateTextNode(css);
            styleElement.AppendChild(textNode);

            // Ensure <head> exists
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Append the style element to <head>
            head.AppendChild(styleElement);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}