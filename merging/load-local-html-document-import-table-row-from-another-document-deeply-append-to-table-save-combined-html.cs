// Load a local HTML document, import a table row from another document deeply, append to a table, and save the combined HTML.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample input files
            string mainPath = "main.html";
            string otherPath = "other.html";
            string outputPath = "combined.html";

            if (!File.Exists(mainPath))
            {
                File.WriteAllText(mainPath,
                    "<!DOCTYPE html><html><body>" +
                    "<table id=\"mainTable\"><tr><td>Main Row 1</td></tr></table>" +
                    "</body></html>");
            }

            if (!File.Exists(otherPath))
            {
                File.WriteAllText(otherPath,
                    "<!DOCTYPE html><html><body>" +
                    "<div><table><tr><td>Imported Row</td></tr></table></div>" +
                    "</body></html>");
            }

            // Load the main document
            HTMLDocument mainDoc = new HTMLDocument(mainPath);
            // Load the other document
            HTMLDocument otherDoc = new HTMLDocument(otherPath);

            // Get the target table in the main document
            Aspose.Html.HTMLTableElement mainTable = (Aspose.Html.HTMLTableElement)mainDoc.GetElementsByTagName("table")[0];

            // Get the row to import from the other document (deeply nested)
            Aspose.Html.HTMLTableRowElement rowToImport = (Aspose.Html.HTMLTableRowElement)otherDoc.GetElementsByTagName("tr")[0];

            // Import the row into the main document
            Aspose.Html.HTMLTableRowElement importedRow = (Aspose.Html.HTMLTableRowElement)mainDoc.ImportNode(rowToImport, true);

            // Append the imported row to the main table
            mainTable.AppendChild(importedRow);

            // Save the combined document
            mainDoc.Save(outputPath);

            System.Console.WriteLine("Combined HTML saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}