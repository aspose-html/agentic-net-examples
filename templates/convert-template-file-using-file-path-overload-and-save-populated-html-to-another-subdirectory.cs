// Convert a template file in a subdirectory using file-path overload and save populated HTML to another subdirectory.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Paths (subdirectories)
            string sourcePath = "templates/template.html";
            string templateDataPath = "templates/data.json";
            string outputPath = "output/result.html";

            // Ensure directories exist
            Directory.CreateDirectory(Path.GetDirectoryName(sourcePath));
            Directory.CreateDirectory(Path.GetDirectoryName(templateDataPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

            // Create minimal sample files if they do not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><h1>{{title}}</h1></body></html>");
            }
            if (!File.Exists(templateDataPath))
            {
                File.WriteAllText(templateDataPath, "{ \"title\": \"Hello, Aspose!\" }");
            }

            // Load template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Load the template HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

            // Convert template (populates placeholders)
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the populated HTML
            resultDoc.Save(outputPath);

            // Clean up
            document.Dispose();
            resultDoc.Dispose();

            Console.WriteLine("Template conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}