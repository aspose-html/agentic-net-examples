// Populate a supplied HTML TABLE template using data_merge foreach over a supplied XML item collection and save the generated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Paths for template, data and result
            string sourcePath = "template.html";
            string dataPath = "data.xml";
            string resultPath = "result.html";

            // Create a minimal HTML template with a table if it doesn't exist
            if (!File.Exists(sourcePath))
            {
                string templateContent = @"<!DOCTYPE html>
<html>
<head><title>Sample Table</title></head>
<body>
<table border='1'>
<thead><tr><th>Name</th><th>Value</th></tr></thead>
<tbody>
{{#items}}
<tr><td>{{name}}</td><td>{{value}}</td></tr>
{{/items}}
</tbody>
</table>
</body>
</html>";
                File.WriteAllText(sourcePath, templateContent);
            }

            // Create a minimal XML data file if it doesn't exist
            if (!File.Exists(dataPath))
            {
                string xmlContent = @"<?xml version='1.0' encoding='utf-8'?>
<items>
    <item>
        <name>Item1</name>
        <value>10</value>
    </item>
    <item>
        <name>Item2</name>
        <value>20</value>
    </item>
    <item>
        <name>Item3</name>
        <value>30</value>
    </item>
</items>";
                File.WriteAllText(dataPath, xmlContent);
            }

            // Load the HTML template document
            var document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

            // Load the XML data for merging
            var templateData = new Aspose.Html.Converters.TemplateData(dataPath);

            // Template load options (default)
            var options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Perform the template merge
            var resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the generated HTML
            resultDoc.Save(resultPath);
            Console.WriteLine($"Generated HTML saved to: {resultPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}