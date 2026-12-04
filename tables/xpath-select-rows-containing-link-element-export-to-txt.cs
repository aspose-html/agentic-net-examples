// Use XPath to select rows containing a link element and export those rows to a TXT file.

using System;
using System.Collections.Generic;
using System.IO;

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
                        <tr><td>Row 1, no link</td></tr>
                        <tr><td><a href='https://example.com'>Link in Row 2</a></td></tr>
                        <tr><td>Row 3, <a href='https://example.org'>another link</a></td></tr>
                        <tr><td>Row 4, no link</td></tr>
                    </table>
                </body>
                </html>";

            // Load HTML document from string (inline content)
            using (Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // XPath to select <tr> elements that contain at least one <a> descendant
                string xpath = "//tr[descendant::a]";

                Aspose.Html.Dom.XPath.IXPathResult result = doc.Evaluate(
                    xpath,
                    doc,
                    null,
                    Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                    null);

                List<string> rowsText = new List<string>();
                Aspose.Html.Dom.Node rowNode;
                while ((rowNode = result.IterateNext()) != null)
                {
                    string text = rowNode.TextContent?.Trim() ?? string.Empty;
                    rowsText.Add(text);
                }

                // Export selected rows to a TXT file
                string outputPath = "SelectedRows.txt";
                File.WriteAllLines(outputPath, rowsText);
                Console.WriteLine($"Exported {rowsText.Count} rows to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}