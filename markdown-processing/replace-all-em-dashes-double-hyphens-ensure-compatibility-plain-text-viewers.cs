// Replace all em dashes with double hyphens to ensure compatibility with plain‑text viewers.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing an em dash (U+2014)
            string htmlContent = "<html><body>Hello\u2014World</body></html>";

            // Load HTML from string with a dummy base URI
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Access the body element
            var bodyElement = (Aspose.Html.HTMLElement)document.Body;

            // Replace em dash with double hyphens
            string original = bodyElement.InnerHTML;
            string replaced = original.Replace("\u2014", "--");
            bodyElement.InnerHTML = replaced;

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