// In supplied local HTML, append the CSS text node to the style element and insert the style element into the head and save the updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Ensure there is a <head> element
            Aspose.Html.HTMLElement head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            // Create a <style> element
            Aspose.Html.HTMLStyleElement styleElement = (Aspose.Html.HTMLStyleElement)document.CreateElement("style");

            // Create a text node with CSS content
            Aspose.Html.Dom.Text cssNode = document.CreateTextNode("body { background-color: rgb(229, 243, 253) }");

            // Append the CSS text node to the style element
            styleElement.AppendChild(cssNode);

            // Append the style element to the head
            head.AppendChild(styleElement);

            // Save the updated HTML document
            document.Save(outputPath);

            System.Console.WriteLine("HTML updated and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}