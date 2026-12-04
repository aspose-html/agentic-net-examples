// Load table_border_named.html, set <table> border-style solid and border-color Navy inline, save table_border_named.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "table_border_named.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample Table</title></head><body><table><tr><td>Cell 1</td><td>Cell 2</td></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Find the first <table> element
            Aspose.Html.Dom.Element table = document.QuerySelector("table");
            if (table != null)
            {
                // Set inline style for border
                table.SetAttribute("style", "border-style: solid; border-color: Navy;");
            }

            // Save the modified document (overwrites the original file)
            document.Save(inputPath);

            Console.WriteLine("Table border style updated and saved to '" + inputPath + "'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}