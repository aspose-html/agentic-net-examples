// Render HTML email templates to PNG with a transparent background for use in marketing assets.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML email template
            string htmlContent = "<html><body style='background:transparent;'><h1>Hello, World!</h1></body></html>";
            string inputPath = "email_template.html";
            System.IO.File.WriteAllText(inputPath, htmlContent);

            string outputPath = "email_template.png";

            // Configure image save options for PNG with transparent background
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
            options.BackgroundColor = System.Drawing.Color.Transparent;

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, "about:blank", options, outputPath);

            System.Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}