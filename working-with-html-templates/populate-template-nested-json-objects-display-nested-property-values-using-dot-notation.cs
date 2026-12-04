// Populate a template with nested JSON objects and display nested property values using dot notation.

using System;
using System.IO;
using Aspose.Html.Loading;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Create a simple HTML template with placeholders for nested JSON properties
            string templatePath = "template.html";
            string templateContent = @"
<html>
<body>
<h1>Hello {{person.name}}!</h1>
<p>Age: {{person.age}}</p>
<p>City: {{person.address.city}}</p>
<p>ZIP: {{person.address.zip}}</p>
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create a JSON file with nested objects
            string jsonPath = "data.json";
            string jsonContent = @"
{
    ""person"": {
        ""name"": ""John Doe"",
        ""age"": 30,
        ""address"": {
            ""city"": ""New York"",
            ""zip"": ""10001""
        }
    }
}";
            File.WriteAllText(jsonPath, jsonContent);

            // Load template options (default)
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Prepare template data from the JSON file
            TemplateData data = new TemplateData(jsonPath);

            // Convert the template using the JSON data
            string outputPath = "output.html";
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, data, loadOptions, outputPath);

            // Display the generated HTML
            string result = File.ReadAllText(outputPath);
            Console.WriteLine("Converted HTML:");
            Console.WriteLine(result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}