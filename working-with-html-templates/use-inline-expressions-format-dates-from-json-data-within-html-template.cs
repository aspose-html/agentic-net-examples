// Use inline expressions to format dates from JSON data within the HTML template.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "template.html");
            string jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "data.json");
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");

            // Create a simple HTML template with an inline expression for date formatting
            // Note: Aspose.HTML template engine supports JavaScript-like expressions.
            string templateContent = @"
<!DOCTYPE html>
<html>
<head>
    <title>Template Example</title>
</head>
<body>
    <p>Original date from JSON: {{date}}</p>
    <p>Formatted date: {{new Date(date).toLocaleDateString('en-US', { year: 'numeric', month: 'short', day: 'numeric' })}}</p>
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create JSON data containing a date string
            string jsonContent = @"{ ""date"": ""2023-08-15T00:00:00"" }";
            File.WriteAllText(jsonPath, jsonContent);

            // Load template data from JSON file
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template using the data and save the result
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine("Template conversion completed successfully.");
            Console.WriteLine("Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during template conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}