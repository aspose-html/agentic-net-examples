// Locate elements by class name and apply an internal CSS rule for background-color.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div class='highlight'>First</div><p class='highlight'>Second</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Ensure <head> exists
            var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create internal CSS rule for background-color
            var styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");
            string css = ".highlight { background-color: #FFCC00; }";
            var textNode = document.CreateTextNode(css);
            styleElement.AppendChild(textNode);
            head.AppendChild(styleElement);

            // Locate elements by class name (optional verification)
            var elements = document.QuerySelectorAll(".highlight");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                System.Console.WriteLine("Found element: " + element.TagName);
            }

            document.Save("output.html");
            System.Console.WriteLine("Document saved to output.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}