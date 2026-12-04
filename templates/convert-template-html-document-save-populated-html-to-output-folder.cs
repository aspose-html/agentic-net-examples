// Convert a template loaded into an HTMLDocument and save the populated HTML to a specified output folder.

using System;
using System.IO;

namespace TemplateConversionExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define paths
                string sourcePath = "template.html";
                string templateDataPath = "data.json";
                string resultPath = "output/populated.html";

                // Ensure sample input files exist
                if (!File.Exists(sourcePath))
                {
                    File.WriteAllText(sourcePath, "<html><body><h1>{{title}}</h1></body></html>");
                }

                if (!File.Exists(templateDataPath))
                {
                    File.WriteAllText(templateDataPath, "{\"title\":\"Hello World\"}");
                }

                // Ensure output directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(resultPath));

                // Load template data
                Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);

                // Load template options
                Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

                // Load the template document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

                // Convert the template (returns a populated HTMLDocument)
                Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, loadOptions);

                // Save the populated HTML
                resultDoc.Save(resultPath);

                // Clean up
                resultDoc.Dispose();
                document.Dispose();

                Console.WriteLine("Template conversion completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}