// Convert a template that contains a foreach loop into an HTML table with dynamic rows.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string templatePath = "template.html";
            string outputPath = "output.html";

            if (!File.Exists(templatePath))
            {
                string templateContent = "<html><body><table border=\"1\"><tr><th>Item</th></tr>{% foreach var item in items %}<tr><td>{{item}}</td></tr>{% end %}</table></body></html>";
                File.WriteAllText(templatePath, templateContent);
            }

            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData("{\"items\":[\"Apple\",\"Banana\",\"Cherry\"]}");
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, data, options, outputPath);

            Console.WriteLine("Template converted successfully to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}