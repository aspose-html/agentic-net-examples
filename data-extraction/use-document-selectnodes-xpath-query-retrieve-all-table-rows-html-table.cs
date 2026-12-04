// Use Document.SelectNodes with an XPath query to retrieve all table rows in an HTML table.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a table
            string htmlContent = @"
                <html>
                    <body>
                        <table>
                            <tr><td>Cell 1A</td><td>Cell 1B</td></tr>
                            <tr><td>Cell 2A</td><td>Cell 2B</td></tr>
                        </table>
                    </body>
                </html>";

            // Load HTML from string (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to select all table row elements
            var xpathResult = document.Evaluate(
                "//table//tr",
                null,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Iterate over the selected rows
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                if (node is Aspose.Html.HTMLTableRowElement row)
                {
                    // Iterate over cells in the current row
                    foreach (var cellNode in row.Cells)
                    {
                        if (cellNode is Aspose.Html.HTMLTableCellElement cell)
                        {
                            string cellText = cell.TextContent?.Trim();
                            Console.WriteLine(cellText);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}