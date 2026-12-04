// Load a local HTML document, create a style element with CreateElement('style'), add CSS rules as a text node, append to head, and export the style element's content.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the local HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element and add CSS rules
            var style = document.CreateElement("style");
            style.TextContent = "body { background-color: rgb(229, 243, 253); }";

            // Get the <head> element and append the style element
            var head = (Aspose.Html.HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            // Export the style element's content
            Console.WriteLine("Style element content:");
            Console.WriteLine(style.TextContent);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}