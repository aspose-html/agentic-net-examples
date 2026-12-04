// Populate a template with CSV data converted to JSON and display it in an HTML table.

using System;
using System.IO;
using System.Text;
using System.Text.Json;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample CSV file
            string csvPath = "data.csv";
            string[] csvLines = new[]
            {
                "Name,Age,Country",
                "Alice,30,USA",
                "Bob,25,Canada",
                "Charlie,35,UK"
            };
            File.WriteAllLines(csvPath, csvLines, Encoding.UTF8);

            // Read CSV and convert to JSON
            string[] lines = File.ReadAllLines(csvPath, Encoding.UTF8);
            if (lines.Length < 2)
                throw new InvalidOperationException("CSV must contain header and at least one data row.");

            string[] headers = lines[0].Split(',');
            var records = new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, string>>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                var dict = new System.Collections.Generic.Dictionary<string, string>();
                for (int j = 0; j < headers.Length && j < values.Length; j++)
                {
                    dict[headers[j].Trim()] = values[j].Trim();
                }
                records.Add(dict);
            }

            string jsonString = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = false });

            // HTML template with placeholder {{json}}
            string templateContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"" />
    <title>CSV Data Table</title>
</head>
<body>
    <h1>CSV Data</h1>
    <script>
        var data = {{json}};
        function renderTable() {
            var table = '<table border=""1""><tr>';
            for (var key in data[0]) {
                table += '<th>' + key + '</th>';
            }
            table += '</tr>';
            for (var i = 0; i < data.length; i++) {
                table += '<tr>';
                for (var key in data[i]) {
                    table += '<td>' + data[i][key] + '</td>';
                }
                table += '</tr>';
            }
            table += '</table>';
            document.body.innerHTML += table;
        }
        renderTable();
    </script>
</body>
</html>";

            // Prepare template data and options
            TemplateData templateData = new TemplateData(jsonString);
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Output HTML file
            string outputPath = "output.html";

            // Convert template
            Aspose.Html.Converters.Converter.ConvertTemplate(templateContent, templateData, loadOptions, outputPath);

            Console.WriteLine($"Template processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}