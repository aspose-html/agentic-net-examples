// Load table_inline_border_hex.html, set <table> inline border-style solid and border-color #ff6600, save table_inline_border_hex.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "table_inline_border_hex.html";

            // Create a minimal sample file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><table><tr><td>Cell</td></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Find the first <table> element
            var table = document.QuerySelector("table");
            if (table != null)
            {
                // Set inline border style and color
                table.SetAttribute("style", "border-style: solid; border-color: #ff6600;");
            }

            // Save the modified document (overwrites the original file)
            document.Save(inputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}