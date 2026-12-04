// Create a CSS selector for the first table element and set its border-color, then save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = "<html><body><table><tr><td>Cell</td></tr></table></body></html>";

            // Load the HTML content into a document (using a dummy base URI)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select the first <table> element
            Aspose.Html.Dom.Element tableElement = document.QuerySelector("table");

            // Set the border-color via the style attribute
            if (tableElement != null)
            {
                tableElement.SetAttribute("style", "border-color: red;");
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}