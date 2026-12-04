// Load a local HTML document, create a custom attribute named 'data-status', set its value, attach to a button, and export the button's outer HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file with a button
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            string htmlContent = "<html><body><button id=\"myBtn\">Click me</button></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            // Load the local HTML document
            using (var document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                // Find the first <button> element
                Aspose.Html.Collections.HTMLCollection buttons = document.GetElementsByTagName("button");
                if (buttons.Length == 0)
                {
                    Console.WriteLine("No button element found.");
                    return;
                }

                var button = (Aspose.Html.HTMLElement)buttons[0];

                // Create a custom attribute 'data-status' and set its value
                var customAttr = document.CreateAttribute("data-status");
                customAttr.Value = "active";

                // Attach the attribute to the button
                button.SetAttributeNode(customAttr);

                // Export the button's outer HTML
                Console.WriteLine(button.OuterHTML);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}