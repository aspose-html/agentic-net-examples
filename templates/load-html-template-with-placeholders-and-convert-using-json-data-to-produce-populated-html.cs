// Load an HTML template with {{...}} placeholders and convert it using JSON data to produce populated HTML.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "result.html";

            if (!File.Exists(templatePath))
            {
                string templateContent = "<html><head><title>{{title}}</title></head><body><h1>{{title}}</h1><p>{{body}}</p></body></html>";
                File.WriteAllText(templatePath, templateContent);
            }

            if (!File.Exists(jsonPath))
            {
                string jsonContent = "{ \"title\": \"Hello Aspose\", \"body\": \"This is populated content.\" }";
                File.WriteAllText(jsonPath, jsonContent);
            }

            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, "", templateData, loadOptions);
            resultDoc.Save(outputPath);

            Console.WriteLine("Template conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}