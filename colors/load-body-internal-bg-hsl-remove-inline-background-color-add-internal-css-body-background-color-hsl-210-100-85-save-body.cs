// Load body_internal_bg_hsl.html, remove inline background-color, add internal CSS body { background-color: hsl(210,100%,85%); }, save body_internal_hsl.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "body_internal_bg_hsl.html";
            string outputPath = "body_internal_hsl.html";

            // Create a minimal sample input file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body style=\"background-color:#ff0000;\">Content</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Get the <body> element
            HTMLElement body = (HTMLElement)document.GetElementsByTagName("body")[0];
            // Remove inline background-color style
            body.Style.RemoveProperty("background-color");

            // Create a <style> element with the desired CSS
            HTMLElement style = (HTMLElement)document.CreateElement("style");
            style.TextContent = "body { background-color: hsl(210,100%,85%); }";

            // Append the <style> element to the <head>
            HTMLElement head = (HTMLElement)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("Document processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}