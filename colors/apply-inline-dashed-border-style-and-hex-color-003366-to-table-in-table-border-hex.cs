// Load table_border_hex.html, apply inline border-style dashed and border-color #003366 to <table>, save table_border_hex.html.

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
            string inputPath = "table_border_hex.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><table><tr><td>Cell</td></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <table> element
            Element table = document.QuerySelector("table");
            if (table != null)
            {
                // Apply inline style for dashed border and specific color
                table.SetAttribute("style", "border-style: dashed; border-color: #003366;");
            }

            // Save the modified document back to the same file
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}