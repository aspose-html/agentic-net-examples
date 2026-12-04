// Create a PowerShell module that wraps .NET Converter methods for quick MHTML to image conversions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";

            // Ensure a minimal MHTML file exists
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<html><body><h1>Sample MHTML</h1></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            string jpegOutput = ConvertMhtmlByFormat(inputPath, "JPEG");
            Console.WriteLine($"JPEG output: {jpegOutput}");

            string xpsOutput = ConvertMhtmlByFormat(inputPath, "XPS");
            Console.WriteLine($"XPS output: {xpsOutput}");

            string docxOutput = ConvertMhtmlByFormat(inputPath, "DOCX");
            Console.WriteLine($"DOCX output: {docxOutput}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static string ConvertMhtmlByFormat(string inputPath, string format)
    {
        if (string.IsNullOrEmpty(inputPath))
            throw new ArgumentException("Input path must be provided.", nameof(inputPath));

        if (!File.Exists(inputPath))
            throw new FileNotFoundException("Input MHTML file not found.", inputPath);

        string outputPath;
        using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
        {
            switch (format.ToUpperInvariant())
            {
                case "JPEG":
                    {
                        var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                        // Optional rendering properties
                        options.UseAntialiasing = true;
                        outputPath = Path.ChangeExtension(inputPath, ".jpg");
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                        break;
                    }
                case "XPS":
                    {
                        var options = new Aspose.Html.Saving.XpsSaveOptions();
                        outputPath = Path.ChangeExtension(inputPath, ".xps");
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                        break;
                    }
                case "DOCX":
                    {
                        var options = new Aspose.Html.Saving.DocSaveOptions();
                        options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                        outputPath = Path.ChangeExtension(inputPath, ".docx");
                        Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                        break;
                    }
                default:
                    throw new NotSupportedException($"Format '{format}' is not supported.");
            }
        }

        return outputPath;
    }
}