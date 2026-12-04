// Use QuerySelector to select the first unordered list and set its border-color using internal CSS.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with an unordered list
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <ul>
                            <li>Item 1</li>
                            <li>Item 2</li>
                        </ul>
                    </body>
                </html>";

            // Load the HTML from the string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select the first <ul> element and set its border-color via inline CSS
            Aspose.Html.Dom.Element ulElement = document.QuerySelector("ul");
            if (ulElement != null)
            {
                ulElement.SetAttribute("style", "border-color: red;");
            }

            // Save the modified document to a file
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