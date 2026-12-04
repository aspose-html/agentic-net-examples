// Load supplied local HTML with Sandbox.Scripts restrictions applied before loading and export existing static tables to CSV.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Path to the local HTML file (creates a sample if missing)
            string inputPath = Path.Combine(Path.GetTempPath(), "sample.html");
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><table><tr><th>Name</th><th>Age</th></tr><tr><td>Alice</td><td>30</td></tr><tr><td>Bob</td><td>25</td></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Apply sandbox restrictions (disable scripts)
            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            // Load the HTML document with the configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath, configuration))
            {
                Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
                if (tables.Length == 0)
                {
                    Console.WriteLine("No tables found in the document.");
                }
                else
                {
                    for (int i = 0; i < tables.Length; i++)
                    {
                        Aspose.Html.HTMLTableElement table = tables[i] as Aspose.Html.HTMLTableElement;
                        if (table == null) continue;

                        List<string> csvLines = new List<string>();
                        for (int r = 0; r < table.Rows.Length; r++)
                        {
                            Aspose.Html.HTMLTableRowElement row = table.Rows[r] as Aspose.Html.HTMLTableRowElement;
                            List<string> cellValues = new List<string>();
                            for (int c = 0; c < row.Cells.Length; c++)
                            {
                                Aspose.Html.HTMLTableCellElement cell = row.Cells[c] as Aspose.Html.HTMLTableCellElement;
                                string text = cell.TextContent ?? string.Empty;
                                // Escape CSV special characters
                                if (text.Contains("\""))
                                    text = text.Replace("\"", "\"\"");
                                if (text.Contains(",") || text.Contains("\"") || text.Contains("\n"))
                                    text = $"\"{text}\"";
                                cellValues.Add(text);
                            }
                            csvLines.Add(string.Join(",", cellValues));
                        }

                        string csvContent = string.Join(Environment.NewLine, csvLines);
                        string csvPath = Path.Combine(Path.GetDirectoryName(inputPath), $"table{i + 1}.csv");
                        File.WriteAllText(csvPath, csvContent);
                        Console.WriteLine($"Exported table {i + 1} to: {csvPath}");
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