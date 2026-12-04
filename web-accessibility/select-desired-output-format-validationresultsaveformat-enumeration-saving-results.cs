// Select the desired output format by using the ValidationResultSaveFormat enumeration before saving results.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal MHTML file (for demonstration purposes)
            string inputPath = "sample.mhtml";
            if (!File.Exists(inputPath))
            {
                // Simple HTML content saved as .mhtml (the converter can handle plain HTML as well)
                string htmlContent = "<html><body><h1>Sample MHTML Content</h1><p>This is a test.</p></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Choose the desired output format
            string format = "JPEG"; // Options: "XPS", "DOCX", "JPEG"

            string outputPath = ConvertMhtmlByFormat(inputPath, format);
            Console.WriteLine($"Conversion completed. Output file: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string ConvertMhtmlByFormat(string inputPath, string format)
    {
        if (string.Equals(format, "XPS", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.XpsSaveOptions();
            string outputPath = "output.xps";
            Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
            return outputPath;
        }
        else if (string.Equals(format, "DOCX", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.DocSaveOptions();
            // Set the document format explicitly (required for DocSaveOptions)
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
            string outputPath = "output.docx";
            Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
            return outputPath;
        }
        else if (string.Equals(format, "JPEG", StringComparison.OrdinalIgnoreCase))
        {
            var imageFormat = Aspose.Html.Rendering.Image.ImageFormat.Jpeg;
            var options = CreateJpegImageSaveOptions(imageFormat);
            string outputPath = "output.jpg";
            Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
            return outputPath;
        }
        else
        {
            throw new ArgumentException($"Unsupported format: {format}");
        }
    }

    static Aspose.Html.Saving.ImageSaveOptions CreateJpegImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat format)
    {
        var options = new Aspose.Html.Saving.ImageSaveOptions(format);
        // Additional image-specific settings can be configured here if needed
        return options;
    }

    static string GetMimeTypeForDocumentOptions(object options)
    {
        if (options is Aspose.Html.Saving.PdfSaveOptions)
            return "application/pdf";
        if (options is Aspose.Html.Saving.DocSaveOptions)
            return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        if (options is Aspose.Html.Saving.XpsSaveOptions)
            return "application/vnd.ms-xpsdocument";
        return "application/octet-stream";
    }

    static string GetMimeTypeForImageFormat(Aspose.Html.Rendering.Image.ImageFormat format)
    {
        if (format == Aspose.Html.Rendering.Image.ImageFormat.Jpeg)
            return "image/jpeg";
        if (format == Aspose.Html.Rendering.Image.ImageFormat.Png)
            return "image/png";
        if (format == Aspose.Html.Rendering.Image.ImageFormat.Gif)
            return "image/gif";
        if (format == Aspose.Html.Rendering.Image.ImageFormat.Bmp)
            return "image/bmp";
        if (format == Aspose.Html.Rendering.Image.ImageFormat.Tiff)
            return "image/tiff";
        return "application/octet-stream";
    }
}