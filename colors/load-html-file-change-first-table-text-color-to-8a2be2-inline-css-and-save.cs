// Load an HTML file, change the first table's text color to #8A2BE2 via inline CSS, and save.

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

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><table><tr><td>Cell 1</td></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first table element
            Aspose.Html.Dom.Element table = document.QuerySelector("table");
            if (table != null)
            {
                // Apply inline CSS to change text color
                table.SetAttribute("style", "color:#8A2BE2;");
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}