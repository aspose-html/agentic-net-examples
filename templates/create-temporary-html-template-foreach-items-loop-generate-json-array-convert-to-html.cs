// Create a temporary HTML template with a {{#foreach Items}} loop, generate JSON array, and convert to HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Create temporary HTML template with a foreach loop
            string templatePath = Path.Combine(Path.GetTempPath(), "template.html");
            string templateContent = @"<html><body><ul>{{#foreach Items}}<li>{{Name}}</li>{{/foreach}}</ul></body></html>";
            File.WriteAllText(templatePath, templateContent);

            // Create temporary JSON data file
            string jsonPath = Path.Combine(Path.GetTempPath(), "data.json");
            string jsonContent = @"{""Items"":[{""Name"":""Item1""},{""Name"":""Item2""},{""Name"":""Item3""}]}";
            File.WriteAllText(jsonPath, jsonContent);

            // Prepare template data and load options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template to an HTML document
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions);

            // Save the resulting HTML
            string outputPath = Path.Combine(Path.GetTempPath(), "result.html");
            htmlDoc.Save(outputPath);

            Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}