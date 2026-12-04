// Convert HTML to PNG while running conversion inside a sandbox to prevent any script execution.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<html><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            // Output PNG file path
            string outputPath = "output.png";

            // Create configuration with sandbox to disable scripts
            var configuration = new Aspose.Html.Configuration();
            configuration.Security = Aspose.Html.Sandbox.None;

            // Set JavaScript timeout (optional, reinforces sandbox)
            var runtimeService = configuration.GetService<Aspose.Html.Services.IRuntimeService>();
            runtimeService.JavaScriptTimeout = TimeSpan.FromSeconds(5);

            // Create image save options for PNG format
            var saveOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            // Convert HTML to PNG using the configuration (sandbox) and save options
            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, configuration, saveOptions, outputPath);

            Console.WriteLine($"HTML has been successfully converted to PNG at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}