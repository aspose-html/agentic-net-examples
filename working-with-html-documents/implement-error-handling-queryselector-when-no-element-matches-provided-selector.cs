// Implement error handling for QuerySelector when no element matches the provided selector.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><div id='test'>Hello, Aspose!</div></body></html>";
            // Load HTML from string (requires base URI)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Attempt to select an element by CSS selector
            var selectedNode = document.QuerySelector("#test");

            if (selectedNode == null)
            {
                Console.WriteLine("Element not found for the given selector.");
            }
            else
            {
                // Cast to HTMLElement to access InnerHTML
                var element = selectedNode as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    Console.WriteLine("Element found. InnerHTML:");
                    Console.WriteLine(element.InnerHTML);
                }
                else
                {
                    Console.WriteLine("Selected node is not an HTMLElement.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}