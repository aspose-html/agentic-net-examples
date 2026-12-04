// Load HTML, set inline border-radius 5px on button elements, then save HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <button>Click Me</button>
    <button>Another Button</button>
</body>
</html>";

            // Load HTML from string (using two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <button> elements
            Aspose.Html.Collections.HTMLCollection buttons = document.GetElementsByTagName("button");

            // Apply inline border-radius style to each button
            for (int i = 0; i < buttons.Length; i++)
            {
                var button = (Aspose.Html.Dom.Element)buttons[i];
                button.SetAttribute("style", "border-radius:5px;");
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}