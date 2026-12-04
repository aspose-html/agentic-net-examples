// Generate HTML document from template using XML data, render to PNG, and save the image file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define template HTML with placeholders
            string htmlCode = "<html><body><h1>${title}</h1><p>${description}</p></body></html>";
            // Define XML data source
            string dataSource = "<root><title>Hello, Aspose!</title><description>This is a generated image.</description></root>";

            // Prepare template options and data
            Aspose.Html.Converters.TemplateContentOptions options = new Aspose.Html.Converters.TemplateContentOptions(dataSource, Aspose.Html.Converters.TemplateContent.XML);
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(options);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template to HTML document
            Aspose.Html.HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlCode, string.Empty, data, loadOptions);

            // Optionally save the generated HTML
            string htmlOutputPath = "generated.html";
            htmlDocument.Save(htmlOutputPath);

            // Render HTML document to PNG image
            string imageOutputPath = "output.png";
            Aspose.Html.Rendering.Image.ImageRenderingOptions imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
            Aspose.Html.Rendering.Image.ImageDevice imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, imageOutputPath);
            htmlDocument.RenderTo(imgDevice);

            System.Console.WriteLine("HTML and PNG have been generated successfully.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}