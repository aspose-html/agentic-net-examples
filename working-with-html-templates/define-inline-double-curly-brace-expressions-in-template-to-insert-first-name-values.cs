// Define inline double‑curly‑brace expressions in the template to insert first name values.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define inline HTML template with double‑curly‑brace placeholder
            string htmlContent = "<html><body><p>Hello, {{firstName}}!</p></body></html>";

            // JSON data for template substitution
            string jsonData = "{\"firstName\":\"John\"}";

            // Load the template as an HTMLDocument (inline content)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Prepare template data
            var data = new Aspose.Html.Converters.TemplateData(jsonData);

            // Load options (default)
            var options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Perform template conversion (returns a new HTMLDocument)
            var resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the resulting HTML to a file
            string outputPath = "output.html";
            resultDocument.Save(outputPath);
            
            Console.WriteLine($"Template conversion completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}