// Set a CSS background-image rule for the body element using a remote image URL.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Background Image Example</title></head><body></body></html>";

            // Create HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the body element
            Aspose.Html.Dom.Element bodyElement = document.QuerySelector("body");

            // Set background-image style using a remote URL
            if (bodyElement != null)
            {
                bodyElement.SetAttribute("style", "background-image: url('https://example.com/flower.png');");
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}