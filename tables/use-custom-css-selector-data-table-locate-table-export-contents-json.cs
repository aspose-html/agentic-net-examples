// Use custom CSS selector "#dataTable" to locate a specific table and export its contents to JSON.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Sample HTML containing a table with id="dataTable"
                string html = "<html><body><table id=\"dataTable\"><tr><td>Header1</td><td>Header2</td></tr><tr><td>Row1Col1</td><td>Row1Col2</td></tr></table></body></html>";

                // Load the HTML document from the string
                var document = new Aspose.Html.HTMLDocument(html, "about:blank");

                // Locate the table using the CSS selector "#dataTable"
                var element = document.QuerySelector("#dataTable");
                if (element == null)
                {
                    System.Console.WriteLine("Table with selector '#dataTable' not found.");
                    return;
                }

                var table = element as Aspose.Html.HTMLTableElement;
                if (table == null)
                {
                    System.Console.WriteLine("The selected element is not a table.");
                    return;
                }

                // Collect table rows and cells
                var rows = table.GetElementsByTagName("tr");
                var tableData = new System.Collections.Generic.List<System.Collections.Generic.List<string>>();

                foreach (var rowNode in rows)
                {
                    if (rowNode is Aspose.Html.HTMLTableRowElement row)
                    {
                        var cells = row.Cells;
                        var rowData = new System.Collections.Generic.List<string>();

                        foreach (var cell in cells)
                        {
                            string cellText = cell.TextContent?.Trim();
                            rowData.Add(cellText);
                        }

                        tableData.Add(rowData);
                    }
                }

                // Serialize the collected data to JSON
                string json = System.Text.Json.JsonSerializer.Serialize(tableData);

                // Save JSON to a file
                System.IO.File.WriteAllText("output.json", json);

                System.Console.WriteLine("Table data exported to output.json");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}