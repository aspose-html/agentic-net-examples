// Instantiate TemplateLoadOptions to specify custom encoding before loading an HTML template file.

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
                string minimalTemplate = "<html><body><h1>Hello, {{name}}!</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalTemplate, System.Text.Encoding.UTF8);
            }

            // Load the template file with a custom encoding (e.g., Windows-1252)
            string templateContent = System.IO.File.ReadAllText(inputPath, System.Text.Encoding.GetEncoding("windows-1252"));

            // Create an HTMLDocument from the template content (base URI is required)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(templateContent, "about:blank");

            // Prepare template data (JSON format)
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData("{\"name\":\"World\"}");

            // Instantiate TemplateLoadOptions and set the available property
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();
            options.NamesAreCaseSensitive = false; // example setting

            // Convert the template
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the resulting document
            resultDocument.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}