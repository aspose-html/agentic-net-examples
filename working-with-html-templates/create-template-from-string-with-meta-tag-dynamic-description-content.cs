// Create a template from a string that includes a meta tag with dynamic description content.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta name=\"description\" content=\"{{description}}\"/></head><body><h1>Hello, World!</h1></body></html>";
            string outputPath = "output.html";

            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
            var data = new Aspose.Html.Converters.TemplateData("{\"description\":\"This is a dynamic description inserted at runtime.\"}");
            var options = new Aspose.Html.Loading.TemplateLoadOptions();

            var resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, data, options);
            resultDocument.Save(outputPath);
            resultDocument.Dispose();
            document.Dispose();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}