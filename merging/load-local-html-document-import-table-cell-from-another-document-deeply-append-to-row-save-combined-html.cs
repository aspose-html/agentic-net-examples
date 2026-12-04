// Load a local HTML document, import a table cell from another document deeply, append to a row, and save the combined HTML.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string doc1Path = "doc1.html";
            string doc2Path = "doc2.html";
            string outputPath = "combined.html";

            // Create minimal sample files if they do not exist
            if (!File.Exists(doc1Path))
            {
                File.WriteAllText(doc1Path,
@"<!DOCTYPE html>
<html>
<head><title>Doc1</title></head>
<body>
<table>
<tr><td>Doc1 Cell 1</td></tr>
</table>
</body>
</html>");
            }

            if (!File.Exists(doc2Path))
            {
                File.WriteAllText(doc2Path,
@"<!DOCTYPE html>
<html>
<head><title>Doc2</title></head>
<body>
<table>
<tr><td>Doc2 Imported Cell</td></tr>
</table>
</body>
</html>");
            }

            // Load the documents
            var doc1 = new Aspose.Html.HTMLDocument(doc1Path);
            var doc2 = new Aspose.Html.HTMLDocument(doc2Path);

            // Get the first table from each document
            var tables1 = doc1.GetElementsByTagName("table");
            var table1 = (Aspose.Html.HTMLTableElement)tables1[0];

            var tables2 = doc2.GetElementsByTagName("table");
            var table2 = (Aspose.Html.HTMLTableElement)tables2[0];

            // Get the first row of the first table in doc1
            var rows1 = table1.Rows;
            var targetRow = (Aspose.Html.HTMLTableRowElement)rows1[0];

            // Get the first cell from the first row of the table in doc2
            var rows2 = table2.Rows;
            var sourceRow = (Aspose.Html.HTMLTableRowElement)rows2[0];
            var cells2 = sourceRow.Cells;
            var sourceCell = (Aspose.Html.HTMLTableCellElement)cells2[0];

            // Import the cell deeply into doc1
            var importedCell = (Aspose.Html.HTMLTableCellElement)doc1.ImportNode(sourceCell, true);

            // Append the imported cell to the target row
            targetRow.AppendChild(importedCell);

            // Save the combined document
            doc1.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}