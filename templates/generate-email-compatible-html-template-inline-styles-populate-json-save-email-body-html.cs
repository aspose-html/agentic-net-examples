// Generate an email-compatible HTML template with inline styles, populate from JSON, and save email body HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample JSON data
            string jsonPath = "data.json";
            if (!File.Exists(jsonPath))
            {
                string jsonContent = @"{ ""Name"": ""John Doe"", ""Email"": ""john@example.com"" }";
                File.WriteAllText(jsonPath, jsonContent);
            }

            // Prepare sample HTML template with inline styles
            string templatePath = "template.html";
            if (!File.Exists(templatePath))
            {
                string templateContent = @"<html><body><p style=""font-size:14px;color:#333;"">Hello {{Name}}, your email is {{Email}}.</p></body></html>";
                File.WriteAllText(templatePath, templateContent);
            }

            // Load template content
            string templateHtml = File.ReadAllText(templatePath);

            // Create template data from JSON
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertTemplate(templateHtml, templateData, loadOptions);

            // Save the resulting email body HTML
            string outputPath = "email_body.html";
            document.Save(outputPath);

            Console.WriteLine($"Email HTML generated and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}