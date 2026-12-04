// Add a new row to existing table using AppendChild and save the updated document.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with a table
            string htmlContent = @"
                <html>
                    <body>
                        <table border='1'>
                            <tr><td>Cell 1</td><td>Cell 2</td></tr>
                        </table>
                    </body>
                </html>";

            // Load the HTML document from the string
            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get the first table element
            Aspose.Html.Collections.HTMLCollection tables = doc.GetElementsByTagName("table");
            if (tables.Length == 0)
                throw new InvalidOperationException("No table found in the document.");

            Aspose.Html.HTMLTableElement table = (Aspose.Html.HTMLTableElement)tables[0];

            // Create a new row
            Aspose.Html.HTMLTableRowElement newRow = (Aspose.Html.HTMLTableRowElement)doc.CreateElement("tr");
            table.AppendChild(newRow);

            // Add cells to the new row
            for (int i = 0; i < 2; i++)
            {
                Aspose.Html.HTMLTableCellElement cell = (Aspose.Html.HTMLTableCellElement)doc.CreateElement("td");
                cell.TextContent = $"New Cell {i + 1}";
                newRow.AppendChild(cell);
            }

            // Save the updated document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            doc.Save(outputPath);

            Console.WriteLine($"Document saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}