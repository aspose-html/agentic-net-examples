// Create a reusable helper class that abstracts Converter calls for all supported MHTML output formats.

using System;
using System.IO;

public static class MhtmlConverterHelper
{
    public static string ConvertMhtmlByFormat(string inputPath, string format)
    {
        if (string.IsNullOrEmpty(inputPath))
            throw new ArgumentException("Input path is null or empty.", nameof(inputPath));
        if (!File.Exists(inputPath))
            throw new FileNotFoundException("Input file not found.", inputPath);
        if (string.IsNullOrEmpty(format))
            throw new ArgumentException("Format is null or empty.", nameof(format));

        string outputPath;
        using (var stream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            switch (format.Trim().ToUpperInvariant())
            {
                case "XPS":
                    var xpsOptions = new Aspose.Html.Saving.XpsSaveOptions();
                    outputPath = Path.ChangeExtension(inputPath, ".xps");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, xpsOptions, outputPath);
                    break;

                case "DOCX":
                    var docOptions = new Aspose.Html.Saving.DocSaveOptions();
                    docOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;
                    outputPath = Path.ChangeExtension(inputPath, ".docx");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, docOptions, outputPath);
                    break;

                case "JPEG":
                    var imgOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    outputPath = Path.ChangeExtension(inputPath, ".jpg");
                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, imgOptions, outputPath);
                    break;

                default:
                    throw new ArgumentException($"Unsupported format: {format}", nameof(format));
            }
        }

        return outputPath;
    }
}

public class Program
{
    public static void Main()
    {
        try
        {
            // Prepare a minimal sample MHTML file (for demonstration purposes)
            string tempDir = Path.GetTempPath();
            string inputPath = Path.Combine(tempDir, "sample.mhtml");
            File.WriteAllText(inputPath, "<html><body>Sample MHTML content</body></html>");

            // Convert to XPS format
            string resultPath = MhtmlConverterHelper.ConvertMhtmlByFormat(inputPath, "XPS");
            Console.WriteLine($"Conversion succeeded. Output file: {resultPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}