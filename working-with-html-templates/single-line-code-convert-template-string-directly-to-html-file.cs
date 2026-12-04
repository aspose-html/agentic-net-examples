// Use a single line of code to convert a template string directly to an HTML file.

using System;

class Program
{
    static void Main()
    {
        string htmlTemplate = "<html><body><h1>{{title}}</h1></body></html>";
        string jsonData = "{\"title\":\"Hello, Aspose!\"}";
        string outputPath = "output.html";

        try
        {
            Aspose.Html.Converters.Converter.ConvertTemplate(
                new Aspose.Html.HTMLDocument(htmlTemplate, ""),
                new Aspose.Html.Converters.TemplateData(jsonData),
                new Aspose.Html.Loading.TemplateLoadOptions()
            ).Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}