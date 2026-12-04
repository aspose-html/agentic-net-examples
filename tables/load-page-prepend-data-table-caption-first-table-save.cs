// Load page.html, prepend a caption 'Data Table' to first table, and save table_caption.html.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "table_caption.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table border='1'>
<tr><th>Header</th></tr>
<tr><td>Cell</td></tr>
</table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first table element
            Aspose.Html.Collections.HTMLCollection tables = doc.GetElementsByTagName("table");
            if (tables.Length > 0)
            {
                var table = (Aspose.Html.HTMLTableElement)tables[0];

                // Create a caption element
                var caption = (Aspose.Html.HTMLElement)doc.CreateElement("caption");
                caption.TextContent = "Data Table";

                // Prepend the caption to the table
                table.InsertBefore(caption, table.FirstChild);
            }

            // Save the modified document
            doc.Save(outputPath);

            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}