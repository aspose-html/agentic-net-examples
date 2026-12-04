// Load HTML, set inline opacity 0.5 on element with id overlay, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an element having id="overlay"
            string htmlContent = "<html><body><div id='overlay'>Overlay Content</div></body></html>";

            // Load the HTML from the string (using a dummy base URI)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the element with id="overlay"
            var overlayElement = document.QuerySelector("#overlay");
            if (overlayElement != null)
            {
                // Set inline opacity to 0.5
                overlayElement.SetAttribute("style", "opacity:0.5;");
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}