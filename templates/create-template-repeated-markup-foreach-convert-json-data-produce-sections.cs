// Create a template with repeated markup using {{#foreach}} and convert it with JSON data to produce sections.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string templatePath = "template.html";
            string jsonPath = "data.json";
            string outputPath = "output.html";

            // Create a simple template with a foreach loop
            string templateContent = @"
<html>
<body>
<h1>Report</h1>
{{#foreach items}}
<div>
<h2>{{title}}</h2>
<p>{{description}}</p>
</div>
{{/foreach}}
</body>
</html>";
            System.IO.File.WriteAllText(templatePath, templateContent);

            // Create JSON data matching the template
            string jsonContent = @"{
  ""items"": [
    { ""title"": ""First"",  ""description"": ""Description of first item."" },
    { ""title"": ""Second"", ""description"": ""Description of second item."" }
  ]
}";
            System.IO.File.WriteAllText(jsonPath, jsonContent);

            // Load template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template using the JSON data
            Aspose.Html.HTMLDocument resultDoc = Aspose.Html.Converters.Converter.ConvertTemplate(templatePath, templateData, loadOptions);

            // Save the resulting HTML
            resultDoc.Save(outputPath);
            Console.WriteLine("Conversion completed. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}