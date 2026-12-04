// Write a wrapper method that selects appropriate ImageSaveOptions based on the desired output image format.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file (created if missing)
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><body><h1>Sample</h1><p>Hello, Aspose.HTML!</p></body></html>");
            }

            // Desired output image format
            string desiredFormat = "jpeg"; // can be jpeg, png, gif, bmp, tiff
            string outputPath = "output." + desiredFormat;

            // Create ImageSaveOptions via wrapper
            Aspose.Html.Saving.ImageSaveOptions options = GetImageSaveOptions(desiredFormat);

            // Get MIME type for the selected image format
            string mimeType = GetMimeTypeForImageFormat(options.Format);
            Console.WriteLine($"Selected image format MIME type: {mimeType}");

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Convert HTML to image
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine($"HTML converted to image successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // Wrapper that creates ImageSaveOptions based on a format string
    static Aspose.Html.Saving.ImageSaveOptions GetImageSaveOptions(string format)
    {
        Aspose.Html.Rendering.Image.ImageFormat imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Png; // default

        switch (format.ToLowerInvariant())
        {
            case "jpeg":
            case "jpg":
                imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Jpeg;
                break;
            case "png":
                imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Png;
                break;
            case "gif":
                imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Gif;
                break;
            case "bmp":
                imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Bmp;
                break;
            case "tiff":
            case "tif":
                imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Tiff;
                break;
        }

        var options = new Aspose.Html.Saving.ImageSaveOptions(imgFormat);
        options.HorizontalResolution = 96;
        options.VerticalResolution = 96;
        return options;
    }

    // Returns MIME type for document save options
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

    // Returns MIME type for a given image format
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