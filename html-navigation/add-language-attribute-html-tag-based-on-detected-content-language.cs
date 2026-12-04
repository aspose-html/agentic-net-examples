// Add a language attribute to the html tag based on detected content language.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello world!</p></body></html>";

            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Simple language detection (placeholder logic)
            string language = "en";
            if (htmlContent.Contains("Bonjour"))
            {
                language = "fr";
            }
            else if (htmlContent.Contains("Hola"))
            {
                language = "es";
            }

            // Add or update the lang attribute on the <html> element
            Aspose.Html.HTMLElement htmlElement = (Aspose.Html.HTMLElement)document.DocumentElement;
            htmlElement.SetAttribute("lang", language);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML saved to '{outputPath}' with lang=\"{language}\".");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}