// Detect the language attribute of the HTML tag and set it to “en‑US” if missing.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content without a language attribute on the <html> tag
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>";

            // Load the HTML content into a document (base URI is a placeholder)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Find the <html> element
            Aspose.Html.Collections.HTMLCollection elements = document.GetElementsByTagName("html");
            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.Dom.Element element = (Aspose.Html.Dom.Element)elements[i];
                string lang = element.GetAttribute("lang");
                if (string.IsNullOrWhiteSpace(lang))
                {
                    element.SetAttribute("lang", "en-US");
                }
            }

            // Save the modified document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}