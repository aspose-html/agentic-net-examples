// Add a command‑line option to specify custom PdfSaveOptions JSON file that overrides default PDF conversion settings.

using System;
using System.IO;
using System.Text.Json;
using System.Drawing;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    class PdfOptionsConfig
    {
        public int? HorizontalResolution { get; set; }
        public int? VerticalResolution { get; set; }
        public string BackgroundColor { get; set; }
        public int? JpegQuality { get; set; }
    }

    static void Main(string[] args)
    {
        try
        {
            // Default input markdown file and output PDF path
            string sourcePath = "sample.md";
            string savePath = "output.pdf";

            // Ensure a minimal sample markdown file exists
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "# Sample Document\n\nThis is a **sample** markdown file.");
            }

            // Load default PDF save options
            PdfSaveOptions options = new PdfSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = Color.White;
            options.JpegQuality = 90;

            // If a JSON file path is provided as the first argument, override options
            if (args.Length > 0 && File.Exists(args[0]))
            {
                string json = File.ReadAllText(args[0]);
                PdfOptionsConfig config = JsonSerializer.Deserialize<PdfOptionsConfig>(json);

                if (config != null)
                {
                    if (config.HorizontalResolution.HasValue)
                        options.HorizontalResolution = config.HorizontalResolution.Value;
                    if (config.VerticalResolution.HasValue)
                        options.VerticalResolution = config.VerticalResolution.Value;
                    if (!string.IsNullOrEmpty(config.BackgroundColor))
                        options.BackgroundColor = Color.FromName(config.BackgroundColor);
                    if (config.JpegQuality.HasValue)
                        options.JpegQuality = config.JpegQuality.Value;
                }
            }

            // Convert markdown to HTMLDocument
            HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

            // Convert HTMLDocument to PDF using the configured options
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

            Console.WriteLine($"PDF successfully saved to '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}