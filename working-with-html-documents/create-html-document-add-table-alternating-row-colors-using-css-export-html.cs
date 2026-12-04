// Create an HTML document, add a table with alternating row colors using CSS, and export to HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a basic HTML document with head and body
            string htmlContent = "<!DOCTYPE html><html><head></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Add CSS for alternating row colors
            var head = (Aspose.Html.HTMLElement)document.QuerySelector("head");
            var style = (Aspose.Html.HTMLElement)document.CreateElement("style");
            style.TextContent = "table tr:nth-child(even) {background-color:#f2f2f2;}";
            head.AppendChild(style);

            // Create a table and add it to the body
            var body = document.Body;
            var table = (Aspose.Html.HTMLTableElement)document.CreateElement("table");
            table.SetAttribute("border", "1");
            body.AppendChild(table);

            // Populate the table with rows and cells
            for (int i = 0; i < 5; i++)
            {
                var row = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
                for (int j = 0; j < 3; j++)
                {
                    var cell = (Aspose.Html.HTMLTableCellElement)row.InsertCell(row.Cells.Length);
                    cell.TextContent = $"Row {i + 1}, Cell {j + 1}";
                }
            }

            // Save the document to an HTML file
            document.Save("output.html");
            System.Console.WriteLine("HTML document with table saved to output.html");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}