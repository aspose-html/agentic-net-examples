// Use {{#foreach}} to generate an unordered list from a JSON array of strings in the output HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Output");
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "result.html");

            string template = "<html><body><ul>{{#foreach items}}<li>{{this}}</li>{{/foreach}}</ul></body></html>";
            string json = "{\"items\":[\"Apple\",\"Banana\",\"Cherry\"]}";

            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(json);
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            Aspose.Html.Converters.Converter.ConvertTemplate(template, data, options, outputPath);

            Console.WriteLine("Template converted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}