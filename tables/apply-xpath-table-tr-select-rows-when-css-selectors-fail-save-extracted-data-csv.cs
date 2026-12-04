// Apply XPath "//table//tr" to select rows when CSS selectors fail, and save extracted data as CSV.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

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
                    <table>
                        <tr><td>Header1</td><td>Header2</td></tr>
                        <tr><td>Row1Col1</td><td>Row1Col2</td></tr>
                        <tr><td>Row2Col1</td><td>Row2Col2</td></tr>
                    </table>
                </body>
                </html>";

            // Load HTML from string using two‑argument constructor
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Evaluate XPath to select all <tr> elements inside any <table>
            IXPathResult xpathResult = document.Evaluate(
                "//table//tr",
                document,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Prepare CSV output
            string outputPath = "output.csv";
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // Iterate over each <tr> node
                Node rowNode;
                while ((rowNode = xpathResult.IterateNext()) != null)
                {
                    // Cast to HTMLTableRowElement to access Cells collection
                    Aspose.Html.HTMLTableRowElement rowElement = rowNode as Aspose.Html.HTMLTableRowElement;
                    if (rowElement == null)
                        continue;

                    HTMLCollection cells = rowElement.Cells;
                    string[] cellTexts = new string[cells.Length];
                    for (int i = 0; i < cells.Length; i++)
                    {
                        Aspose.Html.HTMLTableCellElement cell = cells[i] as Aspose.Html.HTMLTableCellElement;
                        if (cell != null)
                        {
                            // Extract text content of the cell
                            string text = cell.TextContent;
                            // Escape double quotes by doubling them
                            if (text.Contains("\""))
                                text = text.Replace("\"", "\"\"");
                            // Enclose in quotes if needed
                            if (text.Contains(",") || text.Contains("\"") || text.Contains("\n"))
                                text = $"\"{text}\"";
                            cellTexts[i] = text;
                        }
                        else
                        {
                            cellTexts[i] = "";
                        }
                    }

                    // Write CSV line
                    writer.WriteLine(string.Join(",", cellTexts));
                }
            }

            Console.WriteLine($"CSV file saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}