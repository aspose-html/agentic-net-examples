// Load HTML, add internal CSS for page-break after class, then save the file.

using System;
using System.IO;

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
                string sampleHtml = "<!DOCTYPE html><html><head></head><body><div class=\"page-break\">Sample content</div></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <head> element
            Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)document.GetElementsByTagName("head")[0];

            // Create a <style> element with the page-break CSS rule
            Aspose.Html.Dom.Element style = document.CreateElement("style");
            style.TextContent = ".page-break { page-break-after: always; }";

            // Append the style element to the head
            head.AppendChild(style);

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine("HTML file processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}