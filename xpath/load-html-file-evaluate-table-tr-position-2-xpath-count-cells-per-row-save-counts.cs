// Load an HTML file, evaluate "//table/tr[position()=2]" XPath, count cells per row, and save counts.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "cell_counts.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table>
<tr><td>R1C1</td><td>R1C2</td></tr>
<tr><td>R2C1</td><td>R2C2</td><td>R2C3</td></tr>
<tr><td>R3C1</td></tr>
</table>
<table>
<tr><td>A1</td></tr>
<tr><td>A2</td><td>A3</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            HTMLDocument doc = new HTMLDocument(inputPath);

            // Evaluate XPath to select the second <tr> of each table
            IXPathResult xpathResult = doc.Evaluate(
                "//table/tr[position()=2]",
                null,
                null,
                XPathResultType.UnorderedNodeIterator,
                null);

            // Collect cell counts
            List<string> counts = new List<string>();
            Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                HTMLTableRowElement row = node as HTMLTableRowElement;
                if (row != null)
                {
                    int cellCount = row.Cells.Length;
                    counts.Add(cellCount.ToString());
                }
            }

            // Save the counts to a text file
            File.WriteAllLines(outputPath, counts);

            Console.WriteLine("Cell counts saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}