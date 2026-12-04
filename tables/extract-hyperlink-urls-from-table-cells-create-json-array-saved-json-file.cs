// Extract all hyperlink URLs from table cells and create a JSON array saved to a JSON file.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"
<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
<table>
    <tr><td><a href=""https://example.com/page1"">Link 1</a></td></tr>
    <tr><td><a href=""https://example.com/page2"">Link 2</a></td></tr>
</table>
<table>
    <tr><td>No link here</td></tr>
    <tr><td><a href=""https://example.com/page3"">Link 3</a></td></tr>
</table>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Collect hyperlinks from table cells
            List<Dictionary<string, string>> linksList = new List<Dictionary<string, string>>();
            Aspose.Html.Collections.HTMLCollection tables = document.GetElementsByTagName("table");
            for (int t = 0; t < tables.Length; t++)
            {
                Aspose.Html.HTMLElement htmlTable = tables[t] as Aspose.Html.HTMLElement;
                if (htmlTable != null)
                {
                    Aspose.Html.Collections.HTMLCollection links = htmlTable.GetElementsByTagName("a");
                    for (int i = 0; i < links.Length; i++)
                    {
                        Aspose.Html.Dom.Element link = links[i] as Aspose.Html.Dom.Element;
                        if (link != null)
                        {
                            string href = link.GetAttribute("href");
                            string text = link.TextContent != null ? link.TextContent.Trim() : string.Empty;
                            if (!string.IsNullOrEmpty(href))
                            {
                                var item = new Dictionary<string, string>
                                {
                                    { "href", href },
                                    { "text", text }
                                };
                                linksList.Add(item);
                            }
                        }
                    }
                }
            }

            // Serialize to JSON
            string json = JsonSerializer.Serialize(linksList, new JsonSerializerOptions { WriteIndented = true });

            // Save JSON to file
            string jsonPath = "links.json";
            File.WriteAllText(jsonPath, json);

            Console.WriteLine($"Extracted {linksList.Count} link(s) and saved to '{jsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}