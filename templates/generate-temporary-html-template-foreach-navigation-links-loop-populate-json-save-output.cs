// Generate a temporary HTML template with a {{#foreach}} navigation links loop, populate using JSON, and save output.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string templatePath = Path.Combine(Path.GetTempPath(), "template.html");
            string jsonPath = Path.Combine(Path.GetTempPath(), "data.json");
            string outputPath = Path.Combine(Path.GetTempPath(), "output.html");

            // Create a simple HTML template with a foreach loop
            string templateContent = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"" />
    <title>Template Example</title>
</head>
<body>
    <h1>Navigation</h1>
    <ul>
        {{#foreach navigation}}
        <li><a href=""{{href}}"">{{text}}</a></li>
        {{/foreach}}
    </ul>
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create JSON data for the template
            string jsonContent = @"
{
    ""navigation"": [
        { ""href"": ""page1.html"", ""text"": ""Page 1"" },
        { ""href"": ""page2.html"", ""text"": ""Page 2"" }
    ]
}";
            File.WriteAllText(jsonPath, jsonContent);

            // Prepare template load options
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Load JSON data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Convert template to final HTML
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine($"Template processed successfully. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}