// Load an HTML file, add a <style> element with rule "footer { color:#8B008B }" to head, and save.

using System;
using System.IO;
using System.Linq;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><footer>Sample Footer</footer></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <head> element
            HTMLElement head = (HTMLElement)Enumerable.First(document.GetElementsByTagName("head"));

            // Create a <style> element and set its CSS rule
            Element style = document.CreateElement("style");
            style.TextContent = "footer { color:#8B008B }";

            // Append the <style> element to <head>
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("HTML file processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}