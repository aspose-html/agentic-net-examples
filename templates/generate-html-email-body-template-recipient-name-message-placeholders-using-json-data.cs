// Generate an HTML email body from a template with recipient name and message placeholders, using JSON data.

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
            string outputPath = "email.html";

            // Create a simple HTML template with placeholders
            string templateContent = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Email</title>
</head>
<body>
    <h1>Hello {{name}}!</h1>
    <p>{{message}}</p>
</body>
</html>";
            File.WriteAllText(templatePath, templateContent);

            // Create JSON data for placeholders
            string jsonContent = @"{ ""name"": ""John Doe"", ""message"": ""This is a personalized email generated using Aspose.HTML."" }";
            File.WriteAllText(jsonPath, jsonContent);

            // Load template data from JSON
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template with data to final HTML email body
            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine("Email HTML generated at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}