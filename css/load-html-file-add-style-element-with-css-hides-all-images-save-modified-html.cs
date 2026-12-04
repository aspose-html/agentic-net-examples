// Load an HTML file, add a <style> element with CSS that hides all images, and save the modified HTML.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "modified.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src='image.png' alt='sample'><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Create a <style> element with CSS to hide all images
            Element styleElement = document.CreateElement("style");
            styleElement.TextContent = "img { display: none; }";

            // Append the style element to the <head> section
            HTMLElement head = document.GetElementsByTagName("head").First() as HTMLElement;
            if (head != null)
            {
                head.AppendChild(styleElement);
            }
            else
            {
                // Fallback: append to the document root if <head> is missing
                document.DocumentElement.AppendChild(styleElement);
            }

            // Save the modified HTML document
            document.Save(outputPath);

            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}