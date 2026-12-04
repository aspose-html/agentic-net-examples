// Load a template with custom base URL using TemplateLoadOptions to resolve relative links.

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
            // Define paths and base URL
            string inputPath = "template.html";
            string outputPath = "output.html";
            string baseUrl = "https://example.com/";

            // Ensure a minimal template file exists
            if (!File.Exists(inputPath))
            {
                string sampleTemplate = "<html><head><link rel=\"stylesheet\" href=\"styles/main.css\"></head><body><h1>{{title}}</h1></body></html>";
                File.WriteAllText(inputPath, sampleTemplate);
            }

            // Load template content
            string templateContent = File.ReadAllText(inputPath);

            // Prepare template data (empty JSON for this example)
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData("{}");

            // Create load options (default)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with a custom base URL
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertTemplate(templateContent, baseUrl, data, options);

            // Save the resulting document
            document.Save(outputPath);
            Console.WriteLine("Template converted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}