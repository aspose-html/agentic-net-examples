// Develop a GUI application that lets users select MHTML files and choose output format from a dropdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample input MHTML file path (replace with an actual file if needed)
            string inputPath = "sample.mhtml";

            // Example conversions
            string xpsPath = ConvertMhtmlByFormat(inputPath, "XPS");
            Console.WriteLine("XPS output: " + xpsPath);

            string docxPath = ConvertMhtmlByFormat(inputPath, "DOCX");
            Console.WriteLine("DOCX output: " + docxPath);

            string jpegPath = ConvertMhtmlByFormat(inputPath, "JPEG");
            Console.WriteLine("JPEG output: " + jpegPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static string ConvertMhtmlByFormat(string inputPath, string format)
    {
        // Open the MHTML file as a stream
        System.IO.FileStream stream = System.IO.File.OpenRead(inputPath);
        string outputPath;

        switch (format.ToUpperInvariant())
        {
            case "XPS":
                {
                    Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                    outputPath = System.IO.Path.Combine(
                        System.IO.Path.GetDirectoryName(inputPath) ?? "",
                        System.IO.Path.GetFileNameWithoutExtension(inputPath) + ".xps");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    break;
                }
            case "DOCX":
                {
                    Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
                    // Set the document format to DOCX
                    options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                    outputPath = System.IO.Path.Combine(
                        System.IO.Path.GetDirectoryName(inputPath) ?? "",
                        System.IO.Path.GetFileNameWithoutExtension(inputPath) + ".docx");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    break;
                }
            case "JPEG":
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(
                        Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    outputPath = System.IO.Path.Combine(
                        System.IO.Path.GetDirectoryName(inputPath) ?? "",
                        System.IO.Path.GetFileNameWithoutExtension(inputPath) + ".jpg");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                    break;
                }
            default:
                {
                    stream.Dispose();
                    throw new ArgumentException("Unsupported format: " + format);
                }
        }

        stream.Dispose();
        return outputPath;
    }
}