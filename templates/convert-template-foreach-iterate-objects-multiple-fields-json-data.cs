// Convert a template that uses {{#foreach}} to iterate over objects with multiple fields, using JSON data.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            // Define template content with {{#foreach}} loop
            string templateContent = @"
<!DOCTYPE html>
<html>
<head><title>People List</title></head>
<body>
<h1>People</h1>
<ul>
{{#foreach items}}
    <li>Name: {{name}}, Age: {{age}}</li>
{{/foreach}}
</ul>
</body>
</html>";

            // Write template to a temporary file
            string templatePath = Path.Combine(Path.GetTempPath(), "template.html");
            File.WriteAllText(templatePath, templateContent);

            // JSON data for the template
            string jsonData = @"
{
    ""items"": [
        { ""name"": ""Alice"", ""age"": 30 },
        { ""name"": ""Bob"", ""age"": 25 },
        { ""name"": ""Charlie"", ""age"": 28 }
    ]
}";

            // Prepare template data and load options
            TemplateData data = new TemplateData(jsonData);
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Define output path
            string outputPath = Path.Combine(Path.GetTempPath(), "output.html");

            // Perform template conversion
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, data, loadOptions, outputPath);

            Console.WriteLine($"Template conversion completed. Output saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during template conversion: {ex.Message}");
        }
    }
}