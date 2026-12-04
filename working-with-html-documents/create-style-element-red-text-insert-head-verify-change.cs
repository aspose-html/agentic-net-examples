// Create a style element with a red text rule, insert it into head, and verify visual change.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create a simple HTML document from inline content
            string htmlContent = "<html><head></head><body><p>Hello World</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the <head> element
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];

            // Create a <style> element with a red text rule
            var style = document.CreateElement("style");
            style.TextContent = "p { color: red; }";

            // Insert the style element into the head
            head.AppendChild(style);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);

            // Verify that the style rule was saved
            string savedContent = File.ReadAllText(outputPath);
            if (savedContent.Contains("p { color: red; }"))
            {
                Console.WriteLine("Style applied and saved successfully.");
            }
            else
            {
                Console.WriteLine("Style not found in saved document.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}