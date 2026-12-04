// Convert HTML to PNG by reading ImageSaveOptions from a JSON configuration file and applying them.

using System;
using System.IO;
using System.Text.Json;
using System.Drawing;

public class ImageOptionsConfig
{
    public int? HorizontalResolution { get; set; }
    public int? VerticalResolution { get; set; }
    public bool? UseAntialiasing { get; set; }
    public string BackgroundColor { get; set; }
}

class Program
{
    static void Main()
    {
        try
        {
            // Define input, output, and config paths
            string htmlPath = "sample.html";
            string outputPath = "output.png";
            string configPath = "config.json";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Hello World</h1></body></html>");
            }

            // Create a default JSON config if it does not exist
            if (!File.Exists(configPath))
            {
                var defaultConfig = new
                {
                    HorizontalResolution = 300,
                    VerticalResolution = 300,
                    UseAntialiasing = true,
                    BackgroundColor = "White"
                };
                string json = JsonSerializer.Serialize(defaultConfig, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(configPath, json);
            }

            // Load configuration
            string configJson = File.ReadAllText(configPath);
            ImageOptionsConfig config = JsonSerializer.Deserialize<ImageOptionsConfig>(configJson);

            // Configure image save options (PNG format)
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);

            if (config != null)
            {
                if (config.HorizontalResolution.HasValue)
                    options.HorizontalResolution = config.HorizontalResolution.Value;

                if (config.VerticalResolution.HasValue)
                    options.VerticalResolution = config.VerticalResolution.Value;

                if (config.UseAntialiasing.HasValue)
                    options.UseAntialiasing = config.UseAntialiasing.Value;

                if (!string.IsNullOrEmpty(config.BackgroundColor))
                    options.BackgroundColor = ColorTranslator.FromHtml(config.BackgroundColor);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to PNG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("HTML has been successfully converted to PNG.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}