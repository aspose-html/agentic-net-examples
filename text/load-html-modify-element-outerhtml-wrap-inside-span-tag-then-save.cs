// Load HTML, modify an element's OuterHTML to wrap it inside a span tag, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div id='target'>Hello World</div></body></html>";

            // Load HTML from string (inline content)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select the element to wrap
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("#target");
            foreach (Aspose.Html.HTMLElement element in elements)
            {
                string originalOuter = element.OuterHTML;
                element.OuterHTML = $"<span>{originalOuter}</span>";
            }

            // Save the modified document
            document.Save("output.html");
            Console.WriteLine("HTML saved to output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}