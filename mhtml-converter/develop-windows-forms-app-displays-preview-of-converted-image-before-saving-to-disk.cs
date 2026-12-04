// Develop a Windows Forms app that displays a preview of the converted image before saving to disk.

using System;
using System.IO;
using Aspose.Html.Converters;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal MHTML file (simple HTML content saved with .mhtml extension)
            string inputPath = "sample.mhtml";
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<html><body><h1>Sample</h1><p>This is a test.</p></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Convert to JPEG and get the output path
            string outputPath = ConvertMhtmlByFormat(inputPath, "JPEG");
            Console.WriteLine("Converted file saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static string ConvertMhtmlByFormat(string inputPath, string format)
    {
        string outputPath;
        switch (format.ToUpperInvariant())
        {
            case "XPS":
                {
                    var options = new Aspose.Html.Saving.XpsSaveOptions();
                    outputPath = Path.ChangeExtension(inputPath, ".xps");
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
                    break;
                }
            case "DOCX":
                {
                    var options = new Aspose.Html.Saving.DocSaveOptions();
                    outputPath = Path.ChangeExtension(inputPath, ".docx");
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
                    break;
                }
            case "JPEG":
                {
                    var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                    outputPath = Path.ChangeExtension(inputPath, ".jpg");
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputPath, options, outputPath);
                    break;
                }
            default:
                throw new ArgumentException("Unsupported format: " + format);
        }
        return outputPath;
    }
}