// Iterate rows of a selected table with GetElementsByTagName("tr"), writing each row as a line in a TXT file.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = "<html><body><table>" +
                                 "<tr><td>Row1Cell1</td><td>Row1Cell2</td></tr>" +
                                 "<tr><td>Row2Cell1</td><td>Row2Cell2</td></tr>" +
                                 "<tr><td>Row3Cell1</td><td>Row3Cell2</td></tr>" +
                                 "</table></body></html>";

            // Load the HTML document from the string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all tables in the document
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
            if (tables.Length == 0)
            {
                Console.WriteLine("No tables found in the document.");
                return;
            }

            // Select the first table
            if (!(tables[0] is Aspose.Html.HTMLTableElement table))
            {
                Console.WriteLine("The first element is not a table.");
                return;
            }

            // Get all rows (<tr>) of the selected table
            Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");

            // Prepare output file path
            string outputPath = "output.txt";

            using (var writer = new StreamWriter(outputPath, false, Encoding.UTF8))
            {
                // Iterate through each row
                for (int i = 0; i < rows.Length; i++)
                {
                    var rowNode = rows[i];
                    if (rowNode is Aspose.Html.HTMLTableRowElement row)
                    {
                        var cells = row.Cells;
                        var lineBuilder = new StringBuilder();

                        // Concatenate cell texts separated by tabs
                        for (int j = 0; j < cells.Length; j++)
                        {
                            if (cells[j] is Aspose.Html.HTMLTableCellElement cell)
                            {
                                string cellText = cell.TextContent?.Trim() ?? string.Empty;
                                lineBuilder.Append(cellText);
                                if (j < cells.Length - 1)
                                    lineBuilder.Append('\t');
                            }
                        }

                        writer.WriteLine(lineBuilder.ToString());
                    }
                }
            }

            Console.WriteLine($"Table rows have been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}