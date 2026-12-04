// Apply TemplateLoadOptions to enable loading HTML templates that contain external CSS references for styling.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "template.html";
            string outputPath = "output.html";

            // Create a minimal template with an external CSS reference if it does not exist
            if (!File.Exists(inputPath))
            {
                string cssPath = "style.css";
                File.WriteAllText(cssPath, "body { background-color: #e5f3fd; }");
                string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello, World!</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML template
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Prepare template data (empty JSON in this example)
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData("{}");

            // Configure TemplateLoadOptions
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();
            options.NamesAreCaseSensitive = false; // example setting

            // Convert the template
            Aspose.Html.HTMLDocument result = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);

            // Save the resulting document
            result.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}