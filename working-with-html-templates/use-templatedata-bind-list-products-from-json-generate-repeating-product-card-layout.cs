// Use TemplateData to bind a list of products from JSON and generate a repeating product card layout.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML template with a repeating product card layout
            string template = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8' />
    <title>Product Catalog</title>
    <style>
        .card { border: 1px solid #ccc; padding: 10px; margin: 5px; }
        .card h2 { margin: 0; font-size: 1.2em; }
    </style>
</head>
<body>
    <h1>Products</h1>
    {{#products}}
    <div class='card'>
        <h2>{{name}}</h2>
        <p>Price: ${{price}}</p>
    </div>
    {{/products}}
</body>
</html>";

            // JSON data containing a list of products
            string json = @"
{
    ""products"": [
        { ""name"": ""Apple"",  ""price"": 1.20 },
        { ""name"": ""Banana"", ""price"": 0.80 },
        { ""name"": ""Cherry"", ""price"": 2.50 }
    ]
}";

            // Prepare template data and load options
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(json);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert the template with bound data
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertTemplate(template, templateData, loadOptions);

            // Save the resulting HTML to a file
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"HTML generated and saved to '{Path.GetFullPath(outputPath)}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}