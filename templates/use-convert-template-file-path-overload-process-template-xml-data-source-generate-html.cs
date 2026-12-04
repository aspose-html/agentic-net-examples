// Use Converter.ConvertTemplate file-path overload to process a template with an XML data source and generate HTML.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "template.html";
            string templateDataPath = "data.xml";
            string resultPath = "output.html";

            // Create minimal sample files if they do not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><h1>${title}</h1></body></html>");
            }

            if (!File.Exists(templateDataPath))
            {
                File.WriteAllText(templateDataPath, "<data><title>Hello World</title></data>");
            }

            // Load template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);

            // Load template options
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Load the template document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

            // Perform template conversion (returns a new HTMLDocument)
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the resulting HTML
            resultDocument.Save(resultPath);

            // Clean up
            document.Dispose();
            resultDocument.Dispose();

            System.Console.WriteLine("Template conversion completed successfully. Output saved to: " + resultPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error during template conversion: " + ex.Message);
        }
    }
}