// Extract all data‑table rows and calculate the sum of numeric columns for reporting.

using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with a data table
            string htmlContent = @"
                <html>
                <body>
                    <table>
                        <tr><th>Item</th><th>Quantity</th><th>Price</th></tr>
                        <tr><td>Apple</td><td>10</td><td>0.5</td></tr>
                        <tr><td>Banana</td><td>5</td><td>0.3</td></tr>
                        <tr><td>Cherry</td><td>20</td><td>0.2</td></tr>
                    </table>
                </body>
                </html>";

            // Load HTML from string (use two‑argument constructor)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                double sum = 0;

                Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
                foreach (var tableNode in tables)
                {
                    if (tableNode is Aspose.Html.HTMLTableElement table)
                    {
                        Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
                        foreach (var rowNode in rows)
                        {
                            if (rowNode is Aspose.Html.HTMLTableRowElement row)
                            {
                                Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                                foreach (var cell in cells)
                                {
                                    string text = cell.TextContent?.Trim();
                                    if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                                    {
                                        sum += value;
                                    }
                                }
                            }
                        }
                    }
                }

                Console.WriteLine("Total sum of numeric cells: " + sum.ToString(CultureInfo.InvariantCulture));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}