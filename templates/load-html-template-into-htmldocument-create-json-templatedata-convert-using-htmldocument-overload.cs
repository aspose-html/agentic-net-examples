// Load an HTML template into an HTMLDocument, create JSON TemplateData, and convert using HTMLDocument overload.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string inputPath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create a simple HTML template file
            System.IO.File.WriteAllText(inputPath, "<html><body><h1>{{title}}</h1></body></html>");

            // Create a JSON data file for the template
            System.IO.File.WriteAllText(jsonPath, "{\"title\":\"Hello, Aspose!\"}");

            // Load the HTML template into a document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Load the JSON template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Set template load options (default)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template using the HTMLDocument overload
            Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, loadOptions, outputPath);

            // Clean up
            document.Dispose();

            Console.WriteLine("Template conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}