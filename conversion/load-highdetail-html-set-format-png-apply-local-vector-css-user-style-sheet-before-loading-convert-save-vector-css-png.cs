// Load highdetail.html using HTMLDocument, set format to PNG, apply CSS text read from supplied local vector.css through IUserAgentService.UserStyleSheet before loading, convert and save vector_css.png.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Read CSS content
            string cssPath = "vector.css";
            string cssContent = System.IO.File.ReadAllText(cssPath);

            // Configure user agent with the CSS stylesheet
            var configuration = new Aspose.Html.Configuration();
            var userAgent = (Aspose.Html.Services.IUserAgentService)configuration.GetService(typeof(Aspose.Html.Services.IUserAgentService));
            userAgent.UserStyleSheet = cssContent;

            // Load the HTML document with the configuration
            var document = new Aspose.Html.HTMLDocument("highdetail.html", configuration);

            // Set up image save options for PNG format
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert and save the result
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, "vector_css.png");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}