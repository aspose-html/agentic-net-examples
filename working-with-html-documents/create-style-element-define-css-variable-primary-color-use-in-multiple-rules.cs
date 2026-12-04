// Create a style element, define a CSS variable for primary color, and use it in multiple rules.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body><div class='header'>Header</div><p class='footer'>Footer</p></body></html>";

            // Create HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a <style> element
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = @"
:root {
    --primary-color: #3498db;
}
.header {
    background-color: var(--primary-color);
}
.footer {
    color: var(--primary-color);
}";

            // Append the style element to <head>
            Aspose.Html.HTMLElement head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}