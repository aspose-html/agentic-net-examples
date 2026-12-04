// Replace all Markdown tables with CSV code fences to provide raw data format.

using System;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a table
            string htmlContent = "<html><body>" +
                                 "<table>" +
                                 "<tr><th>Name</th><th>Age</th></tr>" +
                                 "<tr><td>Alice</td><td>30</td></tr>" +
                                 "<tr><td>Bob</td><td>25</td></tr>" +
                                 "</table>" +
                                 "</body></html>";

            // Load HTML from string (use two‑argument constructor)
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Get all tables in the document
            HTMLCollection tables = document.GetElementsByTagName("table");

            for (int t = 0; t < tables.Length; t++)
            {
                HTMLTableElement table = (HTMLTableElement)tables[t];

                // Output CSV code fence start
                Console.WriteLine("```csv");

                // Iterate rows
                HTMLCollection rows = table.GetElementsByTagName("tr");
                for (int r = 0; r < rows.Length; r++)
                {
                    HTMLTableRowElement row = (HTMLTableRowElement)rows[r];

                    // Collect header cells (th) and data cells (td)
                    HTMLCollection headerCells = row.GetElementsByTagName("th");
                    HTMLCollection dataCells = row.GetElementsByTagName("td");

                    int totalCells = headerCells.Length + dataCells.Length;
                    StringBuilder csvLine = new StringBuilder();

                    // Process header cells
                    for (int c = 0; c < headerCells.Length; c++)
                    {
                        HTMLTableCellElement cell = (HTMLTableCellElement)headerCells[c];
                        csvLine.Append(cell.TextContent);
                        if (c < totalCells - 1) csvLine.Append(",");
                    }

                    // Process data cells
                    for (int c = 0; c < dataCells.Length; c++)
                    {
                        HTMLTableCellElement cell = (HTMLTableCellElement)dataCells[c];
                        int index = headerCells.Length + c;
                        csvLine.Append(cell.TextContent);
                        if (index < totalCells - 1) csvLine.Append(",");
                    }

                    Console.WriteLine(csvLine.ToString());
                }

                // Output CSV code fence end
                Console.WriteLine("```");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}