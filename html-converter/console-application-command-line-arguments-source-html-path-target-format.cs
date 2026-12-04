// Develop a console application that accepts command‑line arguments for source HTML path and target format.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = args.Length > 0 ? args[0] : "sample.html";
            string format = args.Length > 1 ? args[1].ToLowerInvariant() : "pdf";

            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
                File.WriteAllText(sourcePath, sampleHtml);
            }

            string outputPath = Path.ChangeExtension(sourcePath, GetExtension(format));

            switch (format)
            {
                case "pdf":
                    var pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, pdfOptions, outputPath);
                    break;

                case "png":
                case "jpeg":
                case "jpg":
                case "bmp":
                case "gif":
                case "tiff":
                    var imgOptions = new Aspose.Html.Saving.ImageSaveOptions();
                    Aspose.Html.Rendering.Image.ImageFormat imgFormat;
                    if (format == "png")
                        imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Png;
                    else if (format == "jpeg" || format == "jpg")
                        imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Jpeg;
                    else if (format == "bmp")
                        imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Bmp;
                    else if (format == "gif")
                        imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Gif;
                    else
                        imgFormat = Aspose.Html.Rendering.Image.ImageFormat.Tiff;
                    imgOptions.Format = imgFormat;
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, imgOptions, outputPath);
                    break;

                case "docx":
                case "doc":
                    var docOptions = new Aspose.Html.Saving.DocSaveOptions();
                    docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, docOptions, outputPath);
                    break;

                case "markdown":
                case "md":
                    var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, mdOptions, outputPath);
                    break;

                case "mhtml":
                    var mhtmlOptions = new Aspose.Html.Saving.MHTMLSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, mhtmlOptions, outputPath);
                    break;

                case "xps":
                    var xpsOptions = new Aspose.Html.Saving.XpsSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, xpsOptions, outputPath);
                    break;

                case "txt":
                case "text":
                    var txtOptions = new Aspose.Html.Saving.TextSaveOptions();
                    Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, txtOptions, outputPath);
                    break;

                default:
                    Console.WriteLine($"Unsupported format: {format}");
                    return;
            }

            Console.WriteLine($"Converted '{sourcePath}' to '{outputPath}' as {format.ToUpperInvariant()}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string GetExtension(string format)
    {
        switch (format)
        {
            case "pdf": return "pdf";
            case "png": return "png";
            case "jpeg":
            case "jpg": return "jpg";
            case "bmp": return "bmp";
            case "gif": return "gif";
            case "tiff": return "tiff";
            case "docx":
            case "doc": return "docx";
            case "markdown":
            case "md": return "md";
            case "mhtml": return "mhtml";
            case "xps": return "xps";
            case "txt":
            case "text": return "txt";
            default: return "out";
        }
    }
}