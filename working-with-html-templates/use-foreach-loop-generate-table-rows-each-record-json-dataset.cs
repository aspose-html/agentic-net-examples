// Use a foreach loop to generate table rows for each record in a JSON dataset.

using System;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Sample JSON dataset
            string json = "[{\"Name\":\"Alice\",\"Age\":30},{\"Name\":\"Bob\",\"Age\":25}]";
            JsonDocument jsonDoc = JsonDocument.Parse(json);
            JsonElement root = jsonDoc.RootElement;

            // Create an HTML document with an empty table
            string html = "<html><body><table id='data'></table></body></html>";
            var document = new Aspose.Html.HTMLDocument(html, "about:blank");

            // Locate the table element
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
            Aspose.Html.HTMLTableElement table = null;
            foreach (var tableNode in tables)
            {
                if (tableNode is Aspose.Html.HTMLTableElement t)
                {
                    table = t;
                    break;
                }
            }

            if (table == null)
            {
                Console.WriteLine("Table element not found.");
                return;
            }

            // Optional: add a header row
            var headerRow = (Aspose.Html.HTMLTableRowElement)document.CreateElement("tr");
            var nameHeader = (Aspose.Html.HTMLTableCellElement)document.CreateElement("th");
            nameHeader.TextContent = "Name";
            var ageHeader = (Aspose.Html.HTMLTableCellElement)document.CreateElement("th");
            ageHeader.TextContent = "Age";
            headerRow.AppendChild(nameHeader);
            headerRow.AppendChild(ageHeader);
            table.AppendChild(headerRow);

            // Generate table rows from JSON records
            foreach (JsonElement record in root.EnumerateArray())
            {
                var row = (Aspose.Html.HTMLTableRowElement)document.CreateElement("tr");

                var nameCell = (Aspose.Html.HTMLTableCellElement)document.CreateElement("td");
                nameCell.TextContent = record.GetProperty("Name").GetString();

                var ageCell = (Aspose.Html.HTMLTableCellElement)document.CreateElement("td");
                ageCell.TextContent = record.GetProperty("Age").GetInt32().ToString();

                row.AppendChild(nameCell);
                row.AppendChild(ageCell);
                table.AppendChild(row);
            }

            // Save the resulting HTML
            document.Save("output.html");
            Console.WriteLine("HTML file generated: output.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}