// Set a class attribute in the template, convert with XML data, and save HTML file containing the class.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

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

            // Create a simple template with a placeholder for class attribute
            string templateContent = "<html><body><div class=\"${ClassName}\">Hello, World!</div></body></html>";
            File.WriteAllText(sourcePath, templateContent);

            // Create XML data providing the class name
            string xmlContent = "<root><ClassName>my-class</ClassName></root>";
            File.WriteAllText(templateDataPath, xmlContent);

            // Load template data (XML)
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);

            // Load template options (default)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Load the template HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

            // Perform template conversion
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the resulting HTML
            resultDoc.Save(resultPath);

            Console.WriteLine("Template conversion completed. Output saved to: " + resultPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}