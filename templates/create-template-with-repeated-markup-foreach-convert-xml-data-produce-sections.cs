// Create a template with repeated markup using {{#foreach}} and convert it with XML data to produce sections.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlCode = @"
<!DOCTYPE html>
<html>
<head><title>Sample Report</title></head>
<body>
<h1>Items</h1>
{{#foreach items}}
<div>
<h2>{{title}}</h2>
<p>{{description}}</p>
</div>
{{/foreach}}
</body>
</html>";

            string dataSource = @"
<root>
  <items>
    <item>
      <title>First Item</title>
      <description>This is the first item.</description>
    </item>
    <item>
      <title>Second Item</title>
      <description>This is the second item.</description>
    </item>
  </items>
</root>";

            Aspose.Html.Converters.TemplateContentOptions templateOptions = new Aspose.Html.Converters.TemplateContentOptions(dataSource, Aspose.Html.Converters.TemplateContent.XML);
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templateOptions);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            Aspose.Html.HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlCode, string.Empty, templateData, loadOptions);

            string outputPath = "output.html";
            htmlDocument.Save(outputPath);
            htmlDocument.Dispose();

            Console.WriteLine("Template conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}