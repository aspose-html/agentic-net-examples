// Populate a template with a {{#foreach}} bullet points loop using an XML list of items.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlCode = "<html><body><ul>{{#foreach items}}<li>{{this}}</li>{{/foreach}}</ul></body></html>";
            string dataSource = "<items><item>Apple</item><item>Banana</item><item>Cherry</item></items>";
            var options = new Aspose.Html.Converters.TemplateContentOptions(dataSource, Aspose.Html.Converters.TemplateContent.XML);
            var data = new Aspose.Html.Converters.TemplateData(options);
            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();
            var htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlCode, string.Empty, data, loadOptions);
            string outputPath = "output.html";
            htmlDocument.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}