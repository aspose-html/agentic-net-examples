// Merge a template HTMLDocument with JSON data using Converter.ConvertTemplate and TemplateLoadOptions, producing a populated HTMLDocument.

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

            // Create sample template file if it does not exist
            if (!System.IO.File.Exists(templatePath))
            {
                string sampleTemplate = "<html><body><h1>{{title}}</h1><p>{{description}}</p></body></html>";
                System.IO.File.WriteAllText(templatePath, sampleTemplate);
            }

            // Create sample JSON data file if it does not exist
            if (!System.IO.File.Exists(jsonPath))
            {
                string sampleJson = "{\"title\":\"Hello World\",\"description\":\"This is a sample description.\"}";
                System.IO.File.WriteAllText(jsonPath, sampleJson);
            }

            // Read template content
            string templateContent = System.IO.File.ReadAllText(templatePath);

            // Load template data from JSON file
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Set template load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Merge template with data
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertTemplate(
                templateContent,
                "", // base URL (empty for no relative resources)
                templateData,
                loadOptions
            );

            // Save the populated HTML document
            document.Save(outputPath);
            document.Dispose();

            System.Console.WriteLine("Template merged successfully. Output saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}