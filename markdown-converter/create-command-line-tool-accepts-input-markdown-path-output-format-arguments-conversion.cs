// Create a command‑line tool that accepts input Markdown path and output format arguments for conversion.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Determine input markdown path and desired output format
            string sourcePath = args.Length > 0 ? args[0] : "sample.md";
            string format = args.Length > 1 ? args[1].ToLowerInvariant() : "html";

            // Ensure the markdown file exists; create a minimal one if needed
            if (!File.Exists(sourcePath))
            {
                string sampleContent = "### Hello, World!\r\n[Visit Aspose](https://products.aspose.app/html/family)";
                File.WriteAllText(sourcePath, sampleContent);
                Console.WriteLine($"Created sample markdown file at '{sourcePath}'.");
            }

            // Prepare output path based on format
            string outputDirectory = Path.GetDirectoryName(Path.GetFullPath(sourcePath)) ?? Directory.GetCurrentDirectory();
            string outputFileName = Path.GetFileNameWithoutExtension(sourcePath);
            string outputExtension = format switch
            {
                "pdf" => ".pdf",
                "png" => ".png",
                "jpg" => ".jpg",
                "jpeg" => ".jpeg",
                "docx" => ".docx",
                "txt" => ".txt",
                _ => ".html"
            };
            string outputPath = Path.Combine(outputDirectory, outputFileName + outputExtension);

            // Perform conversion based on requested format
            if (format == "html")
            {
                // Direct markdown-to-HTML conversion
                Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, outputPath);
                Console.WriteLine($"Markdown converted to HTML at '{outputPath}'.");
            }
            else
            {
                // Convert markdown to HTMLDocument first
                using var document = Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath);

                switch (format)
                {
                    case "pdf":
                        var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);
                        Console.WriteLine($"Markdown converted to PDF at '{outputPath}'.");
                        break;

                    case "png":
                    case "jpg":
                    case "jpeg":
                        var imgFormat = format switch
                        {
                            "png" => Aspose.Html.Rendering.Image.ImageFormat.Png,
                            "jpg" => Aspose.Html.Rendering.Image.ImageFormat.Jpeg,
                            "jpeg" => Aspose.Html.Rendering.Image.ImageFormat.Jpeg,
                            _ => Aspose.Html.Rendering.Image.ImageFormat.Png
                        };
                        var imageOptions = new Aspose.Html.Saving.ImageSaveOptions(imgFormat);
                        Aspose.Html.Converters.Converter.ConvertHTML(document, imageOptions, outputPath);
                        Console.WriteLine($"Markdown converted to image at '{outputPath}'.");
                        break;

                    case "docx":
                        var docOptions = new Aspose.Html.Saving.DocSaveOptions();
                        docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                        Aspose.Html.Converters.Converter.ConvertHTML(document, docOptions, outputPath);
                        Console.WriteLine($"Markdown converted to DOCX at '{outputPath}'.");
                        break;

                    case "txt":
                        var textOptions = new Aspose.Html.Saving.TextSaveOptions();
                        Aspose.Html.Converters.Converter.ConvertHTML(document, textOptions, outputPath);
                        Console.WriteLine($"Markdown converted to plain text at '{outputPath}'.");
                        break;

                    default:
                        Console.WriteLine($"Unsupported format '{format}'. Supported formats: html, pdf, png, jpg, jpeg, docx, txt.");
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