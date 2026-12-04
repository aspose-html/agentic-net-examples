// Remove the last row of a table using RemoveChild and save the cleaned HTML file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal HTML file with a table if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body>" +
                                    "<table><tr><td>Row 1, Cell 1</td></tr><tr><td>Row 2, Cell 1</td></tr></table>" +
                                    "</body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Get all table elements
            HTMLCollection tables = doc.GetElementsByTagName("table");
            if (tables.Length > 0)
            {
                // Assume we work with the first table
                HTMLTableElement table = (HTMLTableElement)tables[0];

                // Get rows collection
                HTMLCollection rows = table.Rows;
                if (rows.Length > 0)
                {
                    // Get the last row
                    Element lastRow = (Element)rows[rows.Length - 1];

                    // Remove the last row from its parent
                    lastRow.ParentNode.RemoveChild(lastRow);
                }
            }

            // Save the modified document
            doc.Save(outputPath);

            Console.WriteLine("Last row removed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}