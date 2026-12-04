// Create a temporary JSON data file, reference it with TemplateData, and convert a static template to HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Paths for template, data and output
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create a simple HTML template with placeholders
            File.WriteAllText(templatePath, "<html><body><h1>{{title}}</h1><p>{{message}}</p></body></html>");

            // Create a JSON data file matching the placeholders
            File.WriteAllText(jsonPath, "{\"title\":\"Hello\",\"message\":\"World\"}");

            // Load the JSON data as template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template using the data to an HTML file
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine("Template conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}