// Load an HTML file, extract all table elements, and write each table to separate HTML files.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output directories
            string inputPath = "sample.html";
            string outputDir = "tables_output";

            // Ensure output directory exists
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table><tr><td>Cell 1</td><td>Cell 2</td></tr></table>
<table><tr><td>Another 1</td><td>Another 2</td></tr></table>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Get all table elements
                Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");

                int index = 1;
                foreach (var tableNode in tables)
                {
                    if (tableNode is Aspose.Html.HTMLTableElement table)
                    {
                        // Create a new HTML document to hold the single table
                        string emptyHtml = "<!DOCTYPE html><html><head><title>Table</title></head><body></body></html>";
                        using (Aspose.Html.HTMLDocument tableDoc = new Aspose.Html.HTMLDocument(emptyHtml, "about:blank"))
                        {
                            Aspose.Html.HTMLElement body = tableDoc.Body;
                            // Clone the table node and append to the new document's body
                            body.AppendChild(table.CloneNode(true));

                            // Save the new document to a separate file
                            string outputPath = Path.Combine(outputDir, $"table_{index}.html");
                            tableDoc.Save(outputPath);
                        }

                        index++;
                    }
                }
            }

            Console.WriteLine("Tables have been extracted successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}