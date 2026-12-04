// Insert a table with three rows into an HTML document using DOM methods and save as tableAdded.html.

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
            var doc = new Aspose.Html.HTMLDocument(html, "about:blank");

            var table = (Aspose.Html.HTMLTableElement)doc.CreateElement("table");
            table.Border = "1";

            doc.Body.AppendChild(table);

            for (int i = 0; i < 3; i++)
            {
                var row = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
                for (int j = 0; j < 4; j++)
                {
                    var cell = (Aspose.Html.HTMLTableCellElement)row.InsertCell(row.Cells.Length);
                    cell.TextContent = $"Added Row: {i + 1}";
                }
            }

            doc.Save("tableAdded.html");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}