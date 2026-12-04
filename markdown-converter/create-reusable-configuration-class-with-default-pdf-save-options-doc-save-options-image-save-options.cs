// Create a reusable configuration class that holds default PdfSaveOptions, DocSaveOptions, and ImageSaveOptions instances.

using System;

public class SaveOptionsConfig
{
    public static readonly Aspose.Html.Saving.PdfSaveOptions DefaultPdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

    public static readonly Aspose.Html.Saving.DocSaveOptions DefaultDocOptions = new Aspose.Html.Saving.DocSaveOptions();

    public static readonly Aspose.Html.Saving.ImageSaveOptions DefaultImageOptions;

    static SaveOptionsConfig()
    {
        DefaultImageOptions = new Aspose.Html.Saving.ImageSaveOptions();
        // Default image format set to PNG
        DefaultImageOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Png;
    }
}

public class Program
{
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

    public static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Convert to PDF using default options
            string pdfPath = "sample.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, SaveOptionsConfig.DefaultPdfOptions, pdfPath);
            Console.WriteLine($"PDF saved to '{pdfPath}' with MIME type: {GetMimeTypeForDocumentOptions(SaveOptionsConfig.DefaultPdfOptions)}");

            // Convert to DOCX using default options
            string docxPath = "sample.docx";
            Aspose.Html.Converters.Converter.ConvertHTML(document, SaveOptionsConfig.DefaultDocOptions, docxPath);
            Console.WriteLine($"DOCX saved to '{docxPath}' with MIME type: {GetMimeTypeForDocumentOptions(SaveOptionsConfig.DefaultDocOptions)}");

            // Convert to JPEG image using a specific ImageSaveOptions instance
            var jpegImageOptions = new Aspose.Html.Saving.ImageSaveOptions();
            jpegImageOptions.Format = Aspose.Html.Rendering.Image.ImageFormat.Jpeg;
            string jpegPath = "sample.jpg";
            Aspose.Html.Converters.Converter.ConvertHTML(document, jpegImageOptions, jpegPath);
            Console.WriteLine($"JPEG image saved to '{jpegPath}' with MIME type: {GetMimeTypeForImageFormat(jpegImageOptions.Format)}");

            // Convert to PNG image using the default image options
            string pngPath = "sample.png";
            Aspose.Html.Converters.Converter.ConvertHTML(document, SaveOptionsConfig.DefaultImageOptions, pngPath);
            Console.WriteLine($"PNG image saved to '{pngPath}' with MIME type: {GetMimeTypeForImageFormat(SaveOptionsConfig.DefaultImageOptions.Format)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}