// Highlight code block syntax by assigning a custom CSS class through node property modification.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a code block
            string htmlContent = "<html><body><pre><code>int x = 5;</code></pre></body></html>";

            // Load the HTML from the string (use two‑argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all <code> elements
            Aspose.Html.Collections.NodeList codeElements = document.QuerySelectorAll("code");

            // Assign a custom CSS class to each code element
            foreach (Aspose.Html.HTMLElement element in codeElements)
            {
                element.SetAttribute("class", "custom-syntax");
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}