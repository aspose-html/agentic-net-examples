// Load an HTML file, add a <style> element defining "section { color:#00CED1 }" to head, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><section>Sample</section></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <head> element
            HTMLElement head = (HTMLElement)document.GetElementsByTagName("head")[0];

            // Create a <style> element and set its content
            HTMLElement style = (HTMLElement)document.CreateElement("style");
            style.TextContent = "section { color:#00CED1 }";

            // Append the style element to the head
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