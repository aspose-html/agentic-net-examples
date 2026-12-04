// Select all paragraph elements using a CSS selector and iterate through them to extract plain text.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><p>First paragraph.</p><p>Second paragraph.</p></body></html>";

            // Load HTML from string using two-argument constructor (content, baseUri)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all paragraph elements using CSS selector
            var elements = document.QuerySelectorAll("p");

            // Iterate through the selected elements and extract plain text
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                string text = element.TextContent;
                Console.WriteLine(text);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}