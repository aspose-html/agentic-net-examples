// Load page.html, set border='2' on first table, and save table_bordered.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "table_bordered.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><table><tr><td>Cell</td></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <table> element
            Aspose.Html.Dom.Element tableElement = document.QuerySelector("table");
            if (tableElement != null)
            {
                // Set border attribute to "2"
                tableElement.SetAttribute("border", "2");
            }
            else
            {
                Console.WriteLine("No <table> element found in the document.");
            }

            // Save the modified document
            document.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}