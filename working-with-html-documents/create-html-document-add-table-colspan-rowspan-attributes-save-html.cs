// Create an HTML document, add a table with colspan and rowspan attributes, and save as HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define output HTML file path
            string outputPath = "output.html";

            // Create a new HTML document with minimal markup
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"></head><body></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the body element
            Aspose.Html.HTMLElement body = document.Body;

            // Create a table element
            Aspose.Html.HTMLTableElement table = (Aspose.Html.HTMLTableElement)document.CreateElement("table");
            table.Border = "1";
            table.Align = "center";
            table.SetAttribute("style", "border-collapse:collapse; width:80%;");

            // Append table to body
            body.AppendChild(table);

            // Row 0 with a cell that spans two columns
            Aspose.Html.HTMLTableRowElement row0 = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
            Aspose.Html.HTMLTableCellElement cell00 = (Aspose.Html.HTMLTableCellElement)row0.InsertCell(row0.Cells.Length);
            cell00.SetAttribute("colspan", "2");
            cell00.TextContent = "Header (colspan=2)";

            // Row 1 with a cell that spans two rows and two normal cells
            Aspose.Html.HTMLTableRowElement row1 = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
            Aspose.Html.HTMLTableCellElement cell10 = (Aspose.Html.HTMLTableCellElement)row1.InsertCell(row1.Cells.Length);
            cell10.SetAttribute("rowspan", "2");
            cell10.TextContent = "Side (rowspan=2)";

            Aspose.Html.HTMLTableCellElement cell11 = (Aspose.Html.HTMLTableCellElement)row1.InsertCell(row1.Cells.Length);
            cell11.TextContent = "R1C2";

            Aspose.Html.HTMLTableCellElement cell12 = (Aspose.Html.HTMLTableCellElement)row1.InsertCell(row1.Cells.Length);
            cell12.TextContent = "R1C3";

            // Row 2 (the second row for the rowspan cell)
            Aspose.Html.HTMLTableRowElement row2 = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
            Aspose.Html.HTMLTableCellElement cell21 = (Aspose.Html.HTMLTableCellElement)row2.InsertCell(row2.Cells.Length);
            cell21.TextContent = "R2C2";

            Aspose.Html.HTMLTableCellElement cell22 = (Aspose.Html.HTMLTableCellElement)row2.InsertCell(row2.Cells.Length);
            cell22.TextContent = "R2C3";

            // Save the document as HTML
            document.Save(outputPath);
            Console.WriteLine($"HTML file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}