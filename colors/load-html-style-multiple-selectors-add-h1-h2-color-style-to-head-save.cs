// Load html_style_multiple_selectors.html, create style element with h1, h2 { color:#336699; }, add to head, save html_style_multiple_selectors.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string filePath = "html_style_multiple_selectors.html";

            // Load the existing HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(filePath);

            // Get the <head> element
            Aspose.Html.Collections.HTMLCollection headCollection = document.GetElementsByTagName("head");
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)headCollection[0];

            // Create a new <style> element with the desired CSS
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "h1, h2 { color:#336699; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document back to the same file
            document.Save(filePath);

            Console.WriteLine("Style element added and document saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}