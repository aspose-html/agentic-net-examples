// Load an HTML template with {{...}} placeholders and convert it using XML data to generate populated HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string templatePath = "template.html";
            string dataPath = "data.xml";
            string outputPath = "output.html";

            if (!File.Exists(templatePath))
            {
                string templateContent = "<html><body><h1>{{title}}</h1><p>{{content}}</p></body></html>";
                File.WriteAllText(templatePath, templateContent);
            }

            if (!File.Exists(dataPath))
            {
                string xmlContent = "<root><title>Hello World</title><content>This is a sample.</content></root>";
                File.WriteAllText(dataPath, xmlContent);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(templatePath, new Aspose.Html.Configuration()))
            {
                Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(dataPath);
                Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

                Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, loadOptions);
                resultDoc.Save(outputPath);
                resultDoc.Dispose();
            }

            Console.WriteLine("Template conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}