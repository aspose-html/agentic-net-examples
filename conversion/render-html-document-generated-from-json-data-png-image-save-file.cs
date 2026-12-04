// Render HTML document generated from JSON data to PNG image and save the image file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define output path
            string outputPath = "output.png";

            // HTML template with placeholder
            string htmlCode = "<html><body><h1>Hello, {{name}}!</h1></body></html>";

            // JSON data source
            string dataSource = "{\"name\":\"World\"}";

            // Configure template content options for JSON
            var templateOptions = new Aspose.Html.Converters.TemplateContentOptions(dataSource, Aspose.Html.Converters.TemplateContent.JSON);
            var templateData = new Aspose.Html.Converters.TemplateData(templateOptions);
            var loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template to HTMLDocument
            var htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlCode, string.Empty, templateData, loadOptions);

            // Configure image save options for PNG
            var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTMLDocument to PNG image
            Aspose.Html.Converters.Converter.ConvertHTML(htmlDocument, imageOptions, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}