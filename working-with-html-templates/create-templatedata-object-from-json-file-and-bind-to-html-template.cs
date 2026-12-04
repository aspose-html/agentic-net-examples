// Create a TemplateData object from a JSON file and bind it to an HTML template.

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
            // Create sample JSON data file
            string jsonPath = "data.json";
            string jsonContent = "{\"title\":\"Hello World\",\"name\":\"John Doe\"}";
            File.WriteAllText(jsonPath, jsonContent);

            // Create sample HTML template file
            string templatePath = "template.html";
            string templateContent = "<html><body><h1>{{title}}</h1><p>Name: {{name}}</p></body></html>";
            File.WriteAllText(templatePath, templateContent);

            // Load template data from JSON
            TemplateData templateData = new TemplateData(jsonPath);

            // Set template load options (default)
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Define output path
            string outputPath = "output.html";

            // Perform template binding and conversion
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine($"Template converted and saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}