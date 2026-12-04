// Load input.html, update sidebar inline style to background-color hsla(45,100%,80%,0.9) preserving existing border, save styled.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<aside id=""sidebar"" style=""border: 1px solid black;"">Sample sidebar content</aside>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the sidebar element (using <aside> tag)
            Aspose.Html.Collections.HTMLCollection sidebars = document.GetElementsByTagName("aside");
            if (sidebars.Length > 0)
            {
                HTMLElement sidebar = (HTMLElement)sidebars[0];

                // Preserve existing style and prepend background-color
                string existingStyle = sidebar.GetAttribute("style") ?? string.Empty;
                string newStyle = "background-color: hsla(45,100%,80%,0.9); " + existingStyle;
                sidebar.SetAttribute("style", newStyle);
            }
            else
            {
                Console.WriteLine("Sidebar element not found.");
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Styled HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}