// Create a new Markdown table from a two‑dimensional data array and insert it after a heading.

using System;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample two‑dimensional data array
            string[,] data = new string[,]
            {
                { "Name", "Age", "City" },
                { "Alice", "30", "New York" },
                { "Bob", "25", "London" },
                { "Charlie", "35", "Paris" }
            };

            // Create an empty HTML document (inline content)
            var doc = new Aspose.Html.HTMLDocument("<!DOCTYPE html><html><head></head><body></body></html>", "about:blank");

            // Get reference to the body element
            var body = doc.Body;

            // Create a heading (h1) and add it to the body
            var h1 = (Aspose.Html.HTMLElement)doc.CreateElement("h1");
            h1.AppendChild(doc.CreateTextNode("Sample Table"));
            body.AppendChild(h1);

            // Create a table element
            var table = (Aspose.Html.HTMLTableElement)doc.CreateElement("table");
            table.Border = "1";
            table.Align = "center";

            // Populate the table with rows and cells from the data array
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                var row = (Aspose.Html.HTMLTableRowElement)table.InsertRow(table.Rows.Length);
                for (int j = 0; j < cols; j++)
                {
                    var cell = (Aspose.Html.HTMLTableCellElement)row.InsertCell(row.Cells.Length);
                    cell.AppendChild(doc.CreateTextNode(data[i, j]));
                }
            }

            // Append the table after the heading
            body.AppendChild(table);

            // Convert the HTML document to Markdown and save to a file
            var markdownOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(doc, markdownOptions, "output.md");

            Console.WriteLine("Markdown file 'output.md' has been created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}