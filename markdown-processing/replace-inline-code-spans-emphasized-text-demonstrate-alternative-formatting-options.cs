// Replace inline code spans with emphasized text to demonstrate alternative formatting options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with inline code spans
            string htmlContent = "<html><body><p>This is a <code>sample</code> text with another <code>example</code> code.</p></body></html>";

            // Load HTML from string (use two-argument constructor)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <code> elements
            Aspose.Html.Collections.HTMLCollection codeElements = document.GetElementsByTagName("code");

            // Replace each <code> with <em>
            for (int i = codeElements.Length - 1; i >= 0; i--)
            {
                var codeElement = (Aspose.Html.HTMLElement)codeElements[i];
                var emElement = (Aspose.Html.HTMLElement)document.CreateElement("em");
                emElement.InnerHTML = codeElement.InnerHTML;

                var parent = codeElement.ParentNode;
                parent.ReplaceChild(emElement, codeElement);
            }

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}