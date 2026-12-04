// Load an HTML file, add a <style> element with rule "nav { color:#7B68EE }" to head, and save.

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
                string minimalHtml = "<!DOCTYPE html><html><head></head><body><nav>Sample</nav></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            var head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];

            // Create a <style> element and set its content
            var style = document.CreateElement("style");
            ((Aspose.Html.HTMLElement)style).InnerHTML = "nav { color:#7B68EE }";

            // Append the <style> element to <head>
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"HTML file saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}