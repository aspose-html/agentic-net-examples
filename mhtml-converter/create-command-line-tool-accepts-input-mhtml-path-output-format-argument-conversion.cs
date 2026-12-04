// Create a command‑line tool that accepts input MHTML path and output format argument for conversion.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;
using Aspose.Html.Rendering.Doc;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = args.Length > 0 ? args[0] : "sample.mhtml";
            string format = args.Length > 1 ? args[1] : "XPS";

            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Input file not found: {inputPath}");
                return;
            }

            string outputPath = ConvertMhtmlByFormat(inputPath, format);
            Console.WriteLine($"Converted '{inputPath}' to '{outputPath}' as {format.ToUpperInvariant()}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string ConvertMhtmlByFormat(string inputPath, string format)
    {
        using (FileStream stream = File.OpenRead(inputPath))
        {
            string outputPath;
            switch (format.ToUpperInvariant())
            {
                case "XPS":
                    XpsSaveOptions xpsOptions = new XpsSaveOptions();
                    outputPath = Path.ChangeExtension(inputPath, ".xps");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, xpsOptions, outputPath);
                    break;

                case "DOCX":
                    DocSaveOptions docOptions = new DocSaveOptions();
                    docOptions.DocumentFormat = DocumentFormat.DOCX;
                    outputPath = Path.ChangeExtension(inputPath, ".docx");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, docOptions, outputPath);
                    break;

                case "JPEG":
                    ImageSaveOptions imgOptions = new ImageSaveOptions(ImageFormat.Jpeg);
                    outputPath = Path.ChangeExtension(inputPath, ".jpg");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, imgOptions, outputPath);
                    break;

                default:
                    throw new ArgumentException($"Unsupported format: {format}");
            }

            return outputPath;
        }
    }
}