// Create an HTML template dynamically from a string variable containing markup with data‑binding expressions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define the HTML template with data‑binding expressions
            string templateContent = "<html><body><h1>Hello {{name}}</h1></body></html>";

            // Define the data to bind (JSON format)
            string jsonData = "{\"name\":\"World\"}";

            // Output file path
            string outputPath = "output.html";

            // Load the template from the string (use a dummy base URI)
            Aspose.Html.HTMLDocument templateDocument = new Aspose.Html.HTMLDocument(templateContent, "about:blank");

            // Prepare template data
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(jsonData);

            // Load options (default)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Perform template conversion (returns a new HTMLDocument)
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templateDocument, data, options);

            // Save the resulting HTML to a file
            resultDocument.Save(outputPath);
            
            Console.WriteLine($"Template processed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}