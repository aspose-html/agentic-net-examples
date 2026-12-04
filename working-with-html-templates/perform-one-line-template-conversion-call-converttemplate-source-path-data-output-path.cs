// Perform a one‑line template conversion by calling ConvertTemplate with source path, data, and output path.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string sourcePath = "template.html";
            string templateDataPath = "data.json";
            string resultPath = "output.html";

            // Create minimal sample files if they do not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "<html><body><p>Hello {{name}}</p></body></html>");
            }

            if (!System.IO.File.Exists(templateDataPath))
            {
                System.IO.File.WriteAllText(templateDataPath, "{\"name\":\"World\"}");
            }

            // Prepare template data and load options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateDataPath);
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Perform one‑line template conversion
            Aspose.Html.Converters.Converter.ConvertTemplate(sourcePath, templateData, options, resultPath);

            System.Console.WriteLine("Template conversion completed. Output saved to: " + resultPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}