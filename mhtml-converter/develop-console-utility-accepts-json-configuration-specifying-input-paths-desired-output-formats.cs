// Develop a console utility that accepts JSON configuration specifying input paths and desired output formats.

using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string configPath = "config.json";
            if (args.Length > 0 && !string.IsNullOrWhiteSpace(args[0]))
                configPath = args[0];

            if (!File.Exists(configPath))
            {
                var sampleConfig = new
                {
                    inputs = new[]
                    {
                        new { path = "sample1.html", outputFormat = "pdf" },
                        new { path = "sample2.html", outputFormat = "png" }
                    }
                };
                string json = JsonSerializer.Serialize(sampleConfig, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(configPath, json);
                File.WriteAllText("sample1.html", "<html><body><h1>Sample PDF</h1></body></html>");
                File.WriteAllText("sample2.html", "<html><body><h1>Sample PNG</h1></body></html>");
                Console.WriteLine($"Sample config and input files created at '{Path.GetFullPath(configPath)}'.");
            }

            string configJson = File.ReadAllText(configPath);
            var config = JsonSerializer.Deserialize<Config>(configJson);
            if (config?.Inputs == null)
            {
                Console.WriteLine("No inputs found in configuration.");
                return;
            }

            foreach (var item in config.Inputs)
            {
                if (!File.Exists(item.Path))
                {
                    Console.WriteLine($"Input file not found: {item.Path}");
                    continue;
                }

                string outputPath = GetOutputPath(item.Path, item.OutputFormat);
                try
                {
                    switch (item.OutputFormat.ToLowerInvariant())
                    {
                        case "pdf":
                            var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, pdfOptions, outputPath);
                            break;
                        case "png":
                            var pngOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, pngOptions, outputPath);
                            break;
                        case "jpeg":
                        case "jpg":
                            var jpegOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, jpegOptions, outputPath);
                            break;
                        case "docx":
                            var docOptions = new Aspose.Html.Saving.DocSaveOptions();
                            docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, docOptions, outputPath);
                            break;
                        case "txt":
                            var txtOptions = new Aspose.Html.Saving.TextSaveOptions();
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, txtOptions, outputPath);
                            break;
                        case "markdown":
                            var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, mdOptions, outputPath);
                            break;
                        case "mhtml":
                            var mhtmlOptions = new Aspose.Html.Saving.MHTMLSaveOptions();
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, mhtmlOptions, outputPath);
                            break;
                        case "xps":
                            var xpsOptions = new Aspose.Html.Saving.XpsSaveOptions();
                            Aspose.Html.Converters.Converter.ConvertHTML(item.Path, xpsOptions, outputPath);
                            break;
                        default:
                            Console.WriteLine($"Unsupported output format: {item.OutputFormat}");
                            continue;
                    }
                    Console.WriteLine($"Converted '{item.Path}' to '{outputPath}'.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error converting '{item.Path}': {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }

    static string GetOutputPath(string inputPath, string format)
    {
        string directory = Path.GetDirectoryName(inputPath) ?? "";
        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(inputPath);
        string ext = format.ToLowerInvariant() switch
        {
            "pdf" => ".pdf",
            "png" => ".png",
            "jpeg" => ".jpeg",
            "jpg" => ".jpeg",
            "docx" => ".docx",
            "txt" => ".txt",
            "markdown" => ".md",
            "mhtml" => ".mhtml",
            "xps" => ".xps",
            _ => ".out"
        };
        return Path.Combine(directory, fileNameWithoutExt + ext);
    }

    class Config
    {
        public List<InputItem> Inputs { get; set; }
    }

    class InputItem
    {
        public string Path { get; set; }
        public string OutputFormat { get; set; }
    }
}