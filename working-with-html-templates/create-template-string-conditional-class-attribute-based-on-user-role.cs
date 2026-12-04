// Create a template string that includes a conditional class attribute based on user role.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlTemplate = "<!DOCTYPE html><html><body><div {{if role == 'admin'}}class=\"admin\"{{else}}class=\"user\"{{/if}}>Welcome</div></body></html>";
            var templateDocument = new Aspose.Html.HTMLDocument(htmlTemplate, "about:blank");
            var contentOptions = new Aspose.Html.Converters.TemplateContentOptions("template", Aspose.Html.Converters.TemplateContent.XML);
            var templateData = new Aspose.Html.Converters.TemplateData(contentOptions);
            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            var resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(templateDocument, templateData, loadOptions);
            string outputPath = "output.html";
            resultDocument.Save(outputPath);
            Console.WriteLine("Template processed and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}