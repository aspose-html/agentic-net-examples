// Generate a PNG preview by converting the template to HTML and rendering the result to an image.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Loading;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define template HTML and XML data source
            string htmlCode = "<html><body><h1>Hello, World!</h1></body></html>";
            string dataSource = "<root></root>";

            // Prepare template options and data
            Aspose.Html.Converters.TemplateContentOptions options = new Aspose.Html.Converters.TemplateContentOptions(dataSource, Aspose.Html.Converters.TemplateContent.XML);
            Aspose.Html.Converters.TemplateData data = new Aspose.Html.Converters.TemplateData(options);
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Convert template to HTMLDocument
            Aspose.Html.HTMLDocument htmlDocument = Aspose.Html.Converters.Converter.ConvertTemplate(htmlCode, string.Empty, data, loadOptions);

            // Define output PNG path
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "preview.png");

            // Configure image rendering options
            Aspose.Html.Rendering.Image.ImageRenderingOptions imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();

            // Create image device with the options and output path
            Aspose.Html.Rendering.Image.ImageDevice imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, outputPath);

            // Render HTML document to PNG image
            htmlDocument.RenderTo(imgDevice);

            System.Console.WriteLine("PNG preview generated at: " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}