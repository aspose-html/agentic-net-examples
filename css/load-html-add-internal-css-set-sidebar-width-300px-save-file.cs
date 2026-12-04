// Load HTML, add internal CSS setting sidebar width to 300px, then save file.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><div id=\"sidebar\">Sidebar content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a <style> element with internal CSS
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = "#sidebar { width: 300px; }";

            // Append the style element to the <head>
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("HTML file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}