// Omit checked attribute by providing empty JSON value, convert template, and save HTML without the attribute.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create a minimal template with a placeholder for the checked attribute
            string templateContent = @"<!DOCTYPE html>
<html>
<head><title>Template</title></head>
<body>
<input type=""checkbox"" {{checked}} />
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create JSON data with an empty value for the checked attribute
            string jsonContent = @"{ ""checked"": """" }";
            File.WriteAllText(jsonPath, jsonContent);

            // Prepare template data and load options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template
            Aspose.Html.HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions);

            // Save the resulting HTML
            htmlDocument.Save(outputPath);

            Console.WriteLine("Template conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}