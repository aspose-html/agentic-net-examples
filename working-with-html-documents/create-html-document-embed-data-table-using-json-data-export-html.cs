// Create an HTML document, embed a data table using JSON data, and export to HTML.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // JSON data to be embedded in the table
            string jsonData = "[{\"Name\":\"Alice\",\"Age\":30},{\"Name\":\"Bob\",\"Age\":25}]";

            // Basic HTML skeleton
            string htmlTemplate = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Data Table</title></head><body><h1>Data Table</h1></body></html>";

            // Create an HTML document from the inline content
            var document = new Aspose.Html.HTMLDocument(htmlTemplate, "about:blank");

            // Create table element
            var table = (Aspose.Html.HTMLTableElement)document.CreateElement("table");

            // Create table header
            var thead = (Aspose.Html.HTMLTableSectionElement)document.CreateElement("thead");
            var headerRow = (Aspose.Html.HTMLTableRowElement)document.CreateElement("tr");

            var thName = (Aspose.Html.HTMLTableCellElement)document.CreateElement("th");
            thName.TextContent = "Name";
            var thAge = (Aspose.Html.HTMLTableCellElement)document.CreateElement("th");
            thAge.TextContent = "Age";

            headerRow.AppendChild(thName);
            headerRow.AppendChild(thAge);
            thead.AppendChild(headerRow);
            table.AppendChild(thead);

            // Create table body
            var tbody = (Aspose.Html.HTMLTableSectionElement)document.CreateElement("tbody");

            // Parse JSON and populate rows
            using var jsonDoc = JsonDocument.Parse(jsonData);
            foreach (var item in jsonDoc.RootElement.EnumerateArray())
            {
                var row = (Aspose.Html.HTMLTableRowElement)document.CreateElement("tr");

                var tdName = (Aspose.Html.HTMLTableCellElement)document.CreateElement("td");
                tdName.TextContent = item.GetProperty("Name").GetString();

                var tdAge = (Aspose.Html.HTMLTableCellElement)document.CreateElement("td");
                tdAge.TextContent = item.GetProperty("Age").GetInt32().ToString();

                row.AppendChild(tdName);
                row.AppendChild(tdAge);
                tbody.AppendChild(row);
            }

            table.AppendChild(tbody);

            // Append the table to the document body
            document.Body.AppendChild(table);

            // Save the resulting HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"HTML document with data table saved to '{Path.GetFullPath(outputPath)}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}