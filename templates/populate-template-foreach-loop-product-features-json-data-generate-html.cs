// Populate a template with a {{#foreach}} loop for product features using JSON data and generate HTML.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define file paths
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create sample template if it does not exist
            if (!File.Exists(templatePath))
            {
                string templateContent = @"
<html>
<body>
<h1>Product Features</h1>
<ul>
{{#foreach features}}
<li>{{this}}</li>
{{/foreach}}
</ul>
</body>
</html>";
                File.WriteAllText(templatePath, templateContent);
            }

            // Create sample JSON data if it does not exist
            if (!File.Exists(jsonPath))
            {
                string jsonContent = @"{ ""features"": [""Fast"", ""Reliable"", ""Secure""] }";
                File.WriteAllText(jsonPath, jsonContent);
            }

            // Load template options (default)
            TemplateLoadOptions loadOptions = new TemplateLoadOptions();

            // Load JSON data for the template
            TemplateData templateData = new TemplateData(jsonPath);

            // Convert the template with data to an HTML document
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions);

            // Save the resulting HTML
            document.Save(outputPath);

            Console.WriteLine("HTML generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}