// Create a table element, add header row, populate cells from local data, and save HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample data
            string[] headers = { "First Name", "Last Name", "Age" };
            string[,] rows = {
                { "John", "Doe", "30" },
                { "Jane", "Smith", "25" },
                { "Bob", "Johnson", "40" }
            };

            // Create a new HTML document with a basic structure
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            Aspose.Html.HTMLElement body = document.Body;

            // Create a table element
            Aspose.Html.HTMLTableElement table = (Aspose.Html.HTMLTableElement)document.CreateElement("table");
            table.Border = "1";
            table.Align = "center";
            table.SetAttribute("style", "border-collapse:collapse; width:80%;");

            // Add header row
            Aspose.Html.HTMLTableRowElement headerRow = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
            for (int i = 0; i < headers.Length; i++)
            {
                Aspose.Html.HTMLTableCellElement headerCell = (Aspose.Html.HTMLTableCellElement)headerRow.InsertCell(headerRow.Cells.Length);
                headerCell.TextContent = headers[i];
                headerCell.SetAttribute("style", "font-weight:bold; background-color:#f2f2f2; padding:4px;");
            }

            // Populate data rows
            int rowCount = rows.GetLength(0);
            int colCount = rows.GetLength(1);
            for (int r = 0; r < rowCount; r++)
            {
                Aspose.Html.HTMLTableRowElement dataRow = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
                for (int c = 0; c < colCount; c++)
                {
                    Aspose.Html.HTMLTableCellElement dataCell = (Aspose.Html.HTMLTableCellElement)dataRow.InsertCell(dataRow.Cells.Length);
                    dataCell.TextContent = rows[r, c];
                    dataCell.SetAttribute("style", "padding:4px;");
                }
            }

            // Append the table to the body
            body.AppendChild(table);

            // Save the document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);
            Console.WriteLine($"HTML file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}