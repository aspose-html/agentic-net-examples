// Create an HTML document, add a table with header and rows, and save as HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Output HTML file path
            string outputPath = "output.html";

            // Create a new empty HTML document
            var doc = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = doc.Body;

            // Create a table element
            var table = (Aspose.Html.HTMLTableElement)doc.CreateElement("table");
            table.Border = "1";

            // Append the table to the body
            body.AppendChild(table);

            // Create header row
            var headerRow = (Aspose.Html.HTMLTableRowElement)table.InsertRow(0);
            for (int col = 0; col < 4; col++)
            {
                var headerCell = (Aspose.Html.HTMLTableCellElement)headerRow.InsertCell(headerRow.Cells.Length);
                headerCell.TextContent = $"Header {col + 1}";
            }

            // Add data rows
            for (int i = 0; i < 3; i++)
            {
                var row = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
                for (int j = 0; j < 4; j++)
                {
                    var cell = (Aspose.Html.HTMLTableCellElement)row.InsertCell(row.Cells.Length);
                    cell.TextContent = $"Row {i + 1} Col {j + 1}";
                }
            }

            // Save the document as an HTML file
            doc.Save(outputPath);
            Console.WriteLine($"HTML file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}