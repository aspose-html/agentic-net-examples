// Convert a populated HTML template to a final HTML document using the ConvertTemplate method.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string sourcePath = "template.html";
                string templateDataPath = "data.json";
                string resultPath = "result.html";

                // Create minimal sample files if they do not exist
                if (!System.IO.File.Exists(sourcePath))
                {
                    System.IO.File.WriteAllText(sourcePath, "<html><body><h1>{{title}}</h1></body></html>");
                }

                if (!System.IO.File.Exists(templateDataPath))
                {
                    System.IO.File.WriteAllText(templateDataPath, "{\"title\":\"Hello World\"}");
                }

                // Load template content
                string htmlContent = System.IO.File.ReadAllText(sourcePath);

                // Prepare template data and load options
                Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);
                Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

                // Convert template to final HTML document
                Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(
                    htmlContent,
                    string.Empty,
                    templateData,
                    loadOptions);

                // Save the resulting HTML
                resultDoc.Save(resultPath);
                resultDoc.Dispose();

                Console.WriteLine("Template conversion completed. Output saved to " + resultPath);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}