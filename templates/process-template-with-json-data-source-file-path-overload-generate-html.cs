// Use Converter.ConvertTemplate file-path overload to process a template with a JSON data source and generate HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "result.html";

            // Create a minimal template file if it does not exist
            if (!System.IO.File.Exists(templatePath))
            {
                string templateContent = "<html><body><h1>{{title}}</h1><p>{{description}}</p></body></html>";
                System.IO.File.WriteAllText(templatePath, templateContent);
            }

            // Create a minimal JSON data file if it does not exist
            if (!System.IO.File.Exists(jsonPath))
            {
                string jsonContent = "{ \"title\": \"Hello World\", \"description\": \"This is a sample description.\" }";
                System.IO.File.WriteAllText(jsonPath, jsonContent);
            }

            // Prepare template data and load options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template using the JSON data source
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            System.Console.WriteLine("Template conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error during template conversion: " + ex.Message);
        }
    }
}