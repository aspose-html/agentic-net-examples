// Call Converter.ConvertTemplate with empty base path and TemplateData to generate and save an HTMLDocument.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "template.html";
            string dataPath = "data.json";
            string resultPath = "result.html";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><h1>{{title}}</h1></body></html>");
            }

            if (!File.Exists(dataPath))
            {
                File.WriteAllText(dataPath, "{\"title\":\"Hello World\"}");
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());
            var templateData = new Aspose.Html.Converters.TemplateData(dataPath);
            var options = new Aspose.Html.Loading.TemplateLoadOptions();

            var resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);
            resultDocument.Save(resultPath);

            resultDocument.Dispose();
            document.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}