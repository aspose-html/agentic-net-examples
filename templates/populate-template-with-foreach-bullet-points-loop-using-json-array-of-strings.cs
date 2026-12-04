// Populate a template with a {{#foreach}} bullet points loop using a JSON array of strings.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create a simple template with a foreach loop
            string templateContent = "<ul>\n{{#foreach items}}\n<li>{{this}}</li>\n{{/foreach}}\n</ul>";
            File.WriteAllText(templatePath, templateContent);

            // Create JSON data containing an array of strings
            string jsonContent = "{\"items\":[\"Apple\",\"Banana\",\"Cherry\"]}";
            File.WriteAllText(jsonPath, jsonContent);

            // Load template data from the JSON file
            TemplateData templateData = new TemplateData(jsonPath);

            // Set template load options (default)
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Convert the template using the data and save the result
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine("Template conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}