// Create a method that returns the MIME type of the converted output based on selected save options.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            string format = "JPEG";
            string outputPath = ConvertMhtmlByFormat(inputPath, format);

            string mimeType;
            if (format.Equals("XPS", StringComparison.OrdinalIgnoreCase))
            {
                mimeType = GetMimeTypeForDocumentOptions(new Aspose.Html.Saving.XpsSaveOptions());
            }
            else if (format.Equals("DOCX", StringComparison.OrdinalIgnoreCase))
            {
                mimeType = GetMimeTypeForDocumentOptions(new Aspose.Html.Saving.DocSaveOptions());
            }
            else if (format.Equals("JPEG", StringComparison.OrdinalIgnoreCase))
            {
                var imgOpts = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                mimeType = GetMimeTypeForDocumentOptions(imgOpts);
            }
            else
            {
                mimeType = "application/octet-stream";
            }

            Console.WriteLine($"Converted file: {outputPath}");
            Console.WriteLine($"MIME type: {mimeType}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string ConvertMhtmlByFormat(string inputPath, string format)
    {
        if (format.Equals("XPS", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.XpsSaveOptions();
            string outputPath = Path.ChangeExtension(inputPath, ".xps");
            Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
            return outputPath;
        }
        else if (format.Equals("DOCX", StringComparison.OrdinalIgnoreCase))
        {
            var options = new Aspose.Html.Saving.DocSaveOptions();
            string outputPath = Path.ChangeExtension(inputPath, ".docx");
            Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
            return outputPath;
        }
        else if (format.Equals("JPEG", StringComparison.OrdinalIgnoreCase))
        {
            var imageFormat = Aspose.Html.Rendering.Image.ImageFormat.Jpeg;
            var options = new Aspose.Html.Saving.ImageSaveOptions(imageFormat);
            options.Css.MediaType = Aspose.Html.Rendering.MediaType.Print;
            string outputPath = Path.ChangeExtension(inputPath, ".jpg");
            Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
            return outputPath;
        }
        else
        {
            throw new ArgumentException("Unsupported format: " + format);
        }
    }

    static string GetMimeTypeForDocumentOptions(object options)
    {
        if (options is Aspose.Html.Saving.PdfSaveOptions)
        {
            return "application/pdf";
        }
        else if (options is Aspose.Html.Saving.DocSaveOptions)
        {
            return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        }
        else if (options is Aspose.Html.Saving.XpsSaveOptions)
        {
            return "application/vnd.ms-xpsdocument";
        }
        else if (options is Aspose.Html.Saving.ImageSaveOptions imgOpts)
        {
            return GetMimeTypeForImageFormat(imgOpts.Format);
        }
        else
        {
            return "application/octet-stream";
        }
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