// Load an HTML file, add a <style> element with rule "a { color:#1E90FF }" to head, and save.

using System;
using System.IO;
using System.Linq;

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
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><a href=\"#\">Link</a></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)Enumerable.First(document.GetElementsByTagName("head"));

            // Create a <style> element with the desired CSS rule
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "a { color:#1E90FF }";

            // Append the <style> element to the <head>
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