// Load html_create_style_hsla_body.html, create style element with body { background-color:hsla(200,30%,80%,0.6); }, add to head, save html_create_style_hsla_body.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "html_create_style_hsla_body.html";

            // Ensure the input file exists; create a minimal HTML file if it does not.
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document.
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with the desired CSS.
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            string css = "body { background-color:hsla(200,30%,80%,0.6); }";
            Aspose.Html.Dom.Text textNode = document.CreateTextNode(css);
            styleElement.AppendChild(textNode);

            // Locate the <head> element, creating it if necessary.
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Append the style element to the head.
            head.AppendChild(styleElement);

            // Save the modified document back to the same file.
            document.Save(inputPath);

            Console.WriteLine("Style added and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}