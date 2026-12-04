// Use TemplateData from a JSON file containing nested objects to populate a complex template.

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

            // Create a minimal template file if it does not exist
            if (!File.Exists(templatePath))
            {
                string templateContent = @"
<html>
<head><title>{{title}}</title></head>
<body>
<h1>{{title}}</h1>
<p>Name: {{user.name}}</p>
</body>
</html>";
                File.WriteAllText(templatePath, templateContent);
            }

            // Create a minimal JSON data file if it does not exist
            if (!File.Exists(jsonPath))
            {
                string jsonContent = @"{
    ""title"": ""Hello World"",
    ""user"": {
        ""name"": ""John Doe""
    }
}";
                File.WriteAllText(jsonPath, jsonContent);
            }

            // Load JSON data
            string json = File.ReadAllText(jsonPath);
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(json);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Perform template conversion
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine($"Template conversion completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during template processing:");
            Console.WriteLine(ex.Message);
        }
    }
}