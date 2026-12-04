// Save the populated local HTMLDocument returned by Converter.ConvertTemplate with HTMLDocument.Save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "source.html";
            string templatePath = "template.html";
            string templateDataPath = "data.xml";
            string outputPath = "result.html";

            // Create minimal source HTML file
            File.WriteAllText(sourcePath, "<html><body><h1>Source Content</h1></body></html>");

            // Create minimal template HTML file (could contain placeholders)
            File.WriteAllText(templatePath, "<html><body><h1>{{title}}</h1></body></html>");

            // Create minimal template data XML file
            File.WriteAllText(templateDataPath, "<root><title>Populated Title</title></root>");

            // Load template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);

            // Load template options
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template and obtain populated HTMLDocument
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(
                sourcePath,
                templatePath,
                templateData,
                loadOptions);

            // Save the populated document
            resultDoc.Save(outputPath);

            // Clean up
            resultDoc.Dispose();

            Console.WriteLine("Template conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}