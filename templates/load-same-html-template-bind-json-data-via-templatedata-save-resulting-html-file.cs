// Load same HTML template, bind JSON data via TemplateData, and save resulting HTML file.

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

            // Create minimal template file if it does not exist
            if (!File.Exists(templatePath))
            {
                string templateContent = "<html><body><h1>{{title}}</h1><p>{{message}}</p></body></html>";
                File.WriteAllText(templatePath, templateContent);
            }

            // Create minimal JSON data file if it does not exist
            if (!File.Exists(jsonPath))
            {
                string jsonContent = "{ \"title\": \"Hello World\", \"message\": \"This is a sample message.\" }";
                File.WriteAllText(jsonPath, jsonContent);
            }

            // Load template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template with data
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions);

            // Save the resulting HTML
            resultDocument.Save(outputPath);

            Console.WriteLine("Template conversion completed successfully.");
            Console.WriteLine($"Output saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during template conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}