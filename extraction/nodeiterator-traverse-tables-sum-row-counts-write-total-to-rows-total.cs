// Use NodeIterator to traverse tables, sum all row counts, and write total to rows_total.txt.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file with tables
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table>
<tr><td>1</td></tr>
<tr><td>2</td></tr>
</table>
<table>
<tr><td>A</td></tr>
<tr><td>B</td></tr>
<tr><td>C</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a NodeIterator to walk through element nodes
            INodeIterator iterator = document.CreateNodeIterator(
                document.Body,
                NodeFilter.SHOW_ELEMENT,
                null);

            int totalRows = 0;
            Node node;
            while ((node = iterator.NextNode()) != null)
            {
                if (string.Equals(node.NodeName, "TABLE", StringComparison.OrdinalIgnoreCase))
                {
                    var table = (HTMLTableElement)node;
                    totalRows += table.Rows.Length;
                }
            }

            // Write the total row count to a file
            string outputPath = "rows_total.txt";
            File.WriteAllText(outputPath, totalRows.ToString());

            Console.WriteLine($"Total rows across all tables: {totalRows}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}