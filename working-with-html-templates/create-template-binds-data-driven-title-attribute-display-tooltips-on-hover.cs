// Create a template that binds a data‑driven title attribute to display tooltips on hover.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Loading;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "template.html";
            string outputPath = "output.html";

            // Create a simple HTML template with a data-driven title attribute
            string templateContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"></head><body><h1 title=\"{{title}}\">Hover over me</h1></body></html>";

            // Write the template to a file (optional, shown for completeness)
            File.WriteAllText(inputPath, templateContent);

            // Load the template content (could also read from file)
            string content = File.ReadAllText(inputPath);

            // Prepare template data (JSON format)
            string jsonData = "{\"title\":\"This is a tooltip displayed on hover\"}";
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(jsonData);

            // Template load options (default)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template to an HTMLDocument
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(content, "about:blank", data, options);

            // Save the resulting HTML document
            resultDoc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}