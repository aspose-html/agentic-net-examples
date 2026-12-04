// Use a foreach directive {{#foreach item in collection}} to repeat a table row for each item.

using System;
using System.Collections.Generic;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an empty table body
            string htmlContent = "<html><body>" +
                                 "<table border='1'>" +
                                 "<thead><tr><th>Name</th><th>Age</th></tr></thead>" +
                                 "<tbody></tbody>" +
                                 "</table>" +
                                 "</body></html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Sample data collection
            var items = new List<Dictionary<string, string>>
            {
                new Dictionary<string, string> { { "Name", "Alice" }, { "Age", "30" } },
                new Dictionary<string, string> { { "Name", "Bob" },   { "Age", "25" } },
                new Dictionary<string, string> { { "Name", "Carol" }, { "Age", "28" } }
            };

            // Get the first table in the document
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
            if (tables.Length == 0)
            {
                Console.WriteLine("No table found in the HTML document.");
                return;
            }

            var htmlTable = tables[0] as Aspose.Html.HTMLTableElement;
            if (htmlTable == null)
            {
                Console.WriteLine("Failed to cast the table element.");
                return;
            }

            // Insert rows for each item in the collection
            foreach (var item in items)
            {
                // Insert a new row at the end of the table
                var row = (Aspose.Html.HTMLTableRowElement)htmlTable.InsertRow(htmlTable.Rows.Length);

                // Insert cells for each column (Name, Age)
                var nameCell = (Aspose.Html.HTMLTableCellElement)row.InsertCell(row.Cells.Length);
                nameCell.TextContent = item["Name"];

                var ageCell = (Aspose.Html.HTMLTableCellElement)row.InsertCell(row.Cells.Length);
                ageCell.TextContent = item["Age"];
            }

            // Save the modified HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Modified HTML saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}