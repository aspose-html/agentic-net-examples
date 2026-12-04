// Provide JSON data containing attribute values, convert template, and save populated HTML output.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string json = "{\"title\":\"Hello World\",\"message\":\"This is a sample.\"}";
            string template = "<html><head><title>{{title}}</title></head><body><p>{{message}}</p></body></html>";

            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(json);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertTemplate(template, string.Empty, data, loadOptions);

            string outputPath = "output.html";
            htmlDoc.Save(outputPath);

            Console.WriteLine("Template converted and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}