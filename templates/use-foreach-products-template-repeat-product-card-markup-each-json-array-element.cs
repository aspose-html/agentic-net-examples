// Use {{#foreach Products}} in a template to repeat product card markup for each JSON array element.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string template = "<html><body>{{#foreach Products}}<div class='product'>{{Name}} - {{Price}}</div>{{/foreach}}</body></html>";
            string json = "{\"Products\":[{\"Name\":\"Apple\",\"Price\":\"$1\"},{\"Name\":\"Banana\",\"Price\":\"$0.5\"}]}";

            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(json);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertTemplate(template, templateData, loadOptions);

            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output");
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "result.html");
            document.Save(outputPath);

            Console.WriteLine("Template conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}