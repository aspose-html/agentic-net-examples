// Instantiate TemplateData from a JSON file, use default TemplateLoadOptions, and call ConvertTemplate file-path overload.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "result.html";

            if (!System.IO.File.Exists(templatePath))
            {
                System.IO.File.WriteAllText(templatePath, "<html><body><h1>{{title}}</h1><p>{{content}}</p></body></html>");
            }

            if (!System.IO.File.Exists(jsonPath))
            {
                System.IO.File.WriteAllText(jsonPath, "{ \"title\": \"Hello\", \"content\": \"World\" }");
            }

            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions, outputPath);

            Console.WriteLine("Template conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}