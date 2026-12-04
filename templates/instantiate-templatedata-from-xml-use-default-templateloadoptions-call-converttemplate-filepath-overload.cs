// Instantiate TemplateData from an XML file, use default TemplateLoadOptions, and call ConvertTemplate file-path overload.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "input.html";
            string templateDataPath = "data.xml";
            string resultPath = "output.html";

            // Create minimal sample files if they do not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><h1>Hello, {{name}}!</h1></body></html>");
            }

            if (!File.Exists(templateDataPath))
            {
                File.WriteAllText(templateDataPath, "<root><name>World</name></root>");
            }

            // Load template data from XML file
            TemplateData data = new TemplateData(templateDataPath);

            // Use default template load options
            TemplateLoadOptions options = new TemplateLoadOptions();

            // Convert template using file-path overload
            Aspose.Html.Converters.Converter.ConvertTemplate(sourcePath, data, options, resultPath);

            Console.WriteLine("Template conversion completed successfully.");
            Console.WriteLine("Result saved to: " + resultPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}