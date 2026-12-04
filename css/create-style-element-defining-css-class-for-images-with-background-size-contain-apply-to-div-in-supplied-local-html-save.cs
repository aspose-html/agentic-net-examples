// In supplied local HTML, create a <style> element defining a CSS class for images with background-size:contain and apply it to a div and save the updated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><div id=\"myDiv\"></div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with the desired CSS class
            var styleElement = (Aspose.Html.HTMLElement)document.CreateElement("style");
            styleElement.InnerHTML = ".imgContain { background-size: contain; }";

            // Append the <style> element to the <head>
            var headElement = document.QuerySelector("head");
            if (headElement != null)
            {
                headElement.AppendChild(styleElement);
            }

            // Apply the CSS class to the first <div> element
            var divElement = document.QuerySelector("div");
            if (divElement != null)
            {
                divElement.SetAttribute("class", "imgContain");
            }

            // Save the modified HTML to a new file
            document.Save(outputPath);

            Console.WriteLine($"HTML updated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}