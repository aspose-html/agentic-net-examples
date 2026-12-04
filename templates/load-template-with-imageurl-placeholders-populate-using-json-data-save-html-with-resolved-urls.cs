// Load a template with {{ImageUrl}} placeholders, populate using JSON data, and save HTML with resolved URLs.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string template = "<html><body><img src=\"{{ImageUrl}}\" /></body></html>";
            string json = "{\"ImageUrl\":\"https://example.com/image.png\"}";
            var data = new Aspose.Html.Converters.TemplateData(json);
            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            string outputPath = "output.html";

            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertTemplate(template, data, loadOptions);
            htmlDoc.Save(outputPath);

            Console.WriteLine("HTML generated at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}