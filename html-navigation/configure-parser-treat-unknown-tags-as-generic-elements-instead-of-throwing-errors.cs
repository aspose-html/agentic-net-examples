// Configure the parser to treat unknown tags as generic elements instead of throwing errors.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing an unknown/custom tag.
            string htmlContent = "<html><body><custom-tag>Hello</custom-tag></body></html>";

            // Load the HTML content. The parser treats unknown tags as generic elements by default.
            // There is no API to change this behavior; it is the default handling.
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Retrieve all occurrences of the custom tag.
            Aspose.Html.Collections.HTMLCollection elements = document.GetElementsByTagName("custom-tag");

            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)elements[i];
                Console.WriteLine($"Found element: {element.TagName}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}