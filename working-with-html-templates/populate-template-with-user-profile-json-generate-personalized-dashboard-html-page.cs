// Populate a template with user profile JSON and generate a personalized dashboard HTML page.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a simple HTML template with placeholders
            string templatePath = "template.html";
            string templateContent = "<html><body><h1>Welcome, {{name}}!</h1><p>Age: {{age}}</p></body></html>";
            System.IO.File.WriteAllText(templatePath, templateContent);

            // Create a JSON file with user profile data
            string jsonPath = "profile.json";
            string jsonContent = "{\"name\":\"John Doe\",\"age\":30}";
            System.IO.File.WriteAllText(jsonPath, jsonContent);

            // Load template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Output HTML file path
            string outputPath = "dashboard.html";

            // Generate personalized dashboard HTML
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine("Dashboard generated at: " + System.IO.Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}