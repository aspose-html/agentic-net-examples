// For supplied local HTML, extract IError objects where Success is false and save them as JSON.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><table><tr><td>Cell1</td><td>Cell2</td></tr></table></body></html>";

            // Load document from string using two‑argument constructor (content, baseUri)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Accessibility validation
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var validationResult = validator.Validate(document);
            string report = validationResult.SaveToString();
            Console.WriteLine("Accessibility validation report:");
            Console.WriteLine(report);

            // Find tables and iterate their cells
            var tables = document.GetElementsByTagName("table");
            if (tables.Length > 0)
            {
                for (int i = 0; i < tables.Length; i++)
                {
                    var table = tables[i] as Aspose.Html.HTMLTableElement;
                    if (table != null)
                    {
                        var rows = table.Rows;
                        for (int r = 0; r < rows.Length; r++)
                        {
                            var row = rows[r] as Aspose.Html.HTMLTableRowElement;
                            if (row != null)
                            {
                                var cells = row.Cells;
                                for (int c = 0; c < cells.Length; c++)
                                {
                                    var cell = cells[c];
                                    string cellText = cell.TextContent?.Trim();
                                    Console.WriteLine($"Table {i + 1}, Row {r + 1}, Cell {c + 1}: {cellText}");
                                }
                            }
                        }
                    }
                }
            }

            // Save the document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}