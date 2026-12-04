// Implement a command‑line argument parser that maps short flags to output formats for the conversion utility.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Default input HTML file
            string sourcePath = "sample.html";
            // Ensure sample input exists
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><body><h1>Sample</h1><p>This is a sample HTML file.</p></body></html>");
            }

            // Default format and output
            string format = "html";
            string outputPath = "output.html";

            // Simple flag-to-format mapping
            var flagMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "-h", "html" },
                { "--html", "html" },
                { "-p", "pdf" },
                { "--pdf", "pdf" },
                { "-i", "image" },
                { "--image", "image" },
                { "-m", "markdown" },
                { "--markdown", "markdown" }
            };

            // Parse command‑line arguments
            foreach (var arg in args)
            {
                if (arg.StartsWith("-"))
                {
                    if (flagMap.TryGetValue(arg, out var fmt))
                    {
                        format = fmt;
                    }
                    else if (arg.StartsWith("-s=") || arg.StartsWith("--source="))
                    {
                        var parts = arg.Split(new[] { '=' }, 2);
                        if (parts.Length == 2 && !string.IsNullOrWhiteSpace(parts[1]))
                            sourcePath = parts[1];
                    }
                    else if (arg.StartsWith("-o=") || arg.StartsWith("--output="))
                    {
                        var parts = arg.Split(new[] { '=' }, 2);
                        if (parts.Length == 2 && !string.IsNullOrWhiteSpace(parts[1]))
                            outputPath = parts[1];
                    }
                }
            }

            // Adjust output path based on format if not explicitly set
            if (outputPath == "output.html")
            {
                switch (format)
                {
                    case "pdf":
                        outputPath = "output.pdf";
                        break;
                    case "image":
                        outputPath = "output.png";
                        break;
                    case "markdown":
                        outputPath = "output.md";
                        break;
                    default:
                        outputPath = "output.html";
                        break;
                }
            }

            // Perform conversion based on selected format
            switch (format.ToLowerInvariant())
            {
                case "pdf":
                    {
                        var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, pdfOptions, outputPath);
                        Console.WriteLine($"Converted HTML to PDF: {outputPath}");
                        break;
                    }
                case "image":
                    {
                        var imgOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Png);
                        Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, imgOptions, outputPath);
                        Console.WriteLine($"Converted HTML to Image (PNG): {outputPath}");
                        break;
                    }
                case "markdown":
                    {
                        var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, mdOptions, outputPath);
                        Console.WriteLine($"Converted HTML to Markdown: {outputPath}");
                        break;
                    }
                case "html":
                    {
                        // Simple copy for HTML output
                        File.Copy(sourcePath, outputPath, true);
                        Console.WriteLine($"Copied HTML to: {outputPath}");
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Unsupported format specified.");
                        break;
                    }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}