// Load HTML, read style attribute of first heading, write value to a CSS file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a heading
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1 style=\"color: red; font-size: 24px;\">Hello World</h1></body></html>";

            // Load the HTML document from the string (base URI is a placeholder)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the first heading element (h1)
            var heading = document.QuerySelector("h1");
            if (heading != null)
            {
                // Read the value of the style attribute
                string styleValue = heading.GetAttribute("style");

                // Write the style value to a CSS file
                string cssFilePath = "headingStyle.css";
                System.IO.File.WriteAllText(cssFilePath, styleValue ?? string.Empty);

                System.Console.WriteLine($"Style attribute saved to '{cssFilePath}'.");
            }
            else
            {
                System.Console.WriteLine("No heading element found in the document.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}