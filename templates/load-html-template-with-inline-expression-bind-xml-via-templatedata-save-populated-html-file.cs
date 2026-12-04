// Load HTML template with inline expression, bind XML via TemplateData, and save populated HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "template.html";
            string outputPath = "output.html";

            // Create a minimal template file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string templateContent = "<html><body><h1>${title}</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, templateContent);
            }

            // XML data to bind to the template
            string xmlData = "<data><title>Hello from XML</title></data>";

            // Load the template as an HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Prepare template data
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(xmlData);

            // Load options (default settings)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Perform template conversion
            Aspose.Html.HTMLDocument result = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the populated HTML
            result.Save(outputPath);

            Console.WriteLine($"Populated HTML saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}