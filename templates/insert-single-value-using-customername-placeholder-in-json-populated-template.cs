// Insert a single value using {{CustomerName}} placeholder in a template populated from JSON data.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create a simple HTML template with a placeholder
            string templateContent = "<html><body><h1>Hello {{CustomerName}}</h1></body></html>";
            File.WriteAllText(templatePath, templateContent);

            // Create JSON data for the placeholder
            string jsonContent = "{ \"CustomerName\": \"John Doe\" }";
            File.WriteAllText(jsonPath, jsonContent);

            // Load template options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Load JSON data as template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Convert the template using the data
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions);

            // Save the resulting HTML
            htmlDoc.Save(outputPath);

            Console.WriteLine("Template processed and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}