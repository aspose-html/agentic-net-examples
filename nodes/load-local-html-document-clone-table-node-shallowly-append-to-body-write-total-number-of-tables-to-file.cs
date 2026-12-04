// Load a local HTML document, clone a table node shallowly, append the clone to the body, and write the total number of tables to a file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputCountPath = "tables_count.txt";

            // Create a minimal HTML file with a table if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table><tr><td>Cell 1</td></tr></table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            var doc = new Aspose.Html.HTMLDocument(inputPath);

            // Get the body element
            Aspose.Html.HTMLElement body = doc.Body;

            // Get all table elements
            Aspose.Html.Collections.HTMLCollection tables = doc.GetElementsByTagName("table");

            // Clone the first table shallowly and append the clone to the body
            if (tables.Length > 0)
            {
                Aspose.Html.HTMLElement table = (Aspose.Html.HTMLElement)tables[0];
                Aspose.Html.Dom.Node clonedNode = ((Aspose.Html.Dom.Node)table).CloneNode(false);
                body.AppendChild(clonedNode);
            }

            // After appending, the collection reflects the new table
            int totalTables = tables.Length;

            // Write the total number of tables to a file
            File.WriteAllText(outputCountPath, totalTables.ToString());

            // Optionally, save the modified document
            // doc.Save("modified.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}