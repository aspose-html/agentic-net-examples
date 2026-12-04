// Create a template file on disk with header, footer, and content placeholders, and populate using JSON data.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Paths for template, JSON data, and output
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create a simple HTML template with placeholders
            string templateContent = @"
<!DOCTYPE html>
<html>
<head><title>Template Example</title></head>
<body>
<div id='header'>{{header}}</div>
<div id='content'>{{content}}</div>
<div id='footer'>{{footer}}</div>
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create JSON data matching the placeholders
            string jsonContent = @"{
  ""header"": ""Sample Header"",
  ""content"": ""This is the main content populated from JSON."",
  ""footer"": ""Sample Footer""
}";
            File.WriteAllText(jsonPath, jsonContent);

            // Load template data from JSON
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template using the JSON data
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine($"Template conversion completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}