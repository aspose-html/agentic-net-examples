// Implement a method that returns a dictionary mapping each supported output format to its conversion success flag.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            string mhtmlPath = "sample.mhtml";
            if (!File.Exists(mhtmlPath))
            {
                // Create a minimal MHTML-like file (for demonstration purposes)
                File.WriteAllText(mhtmlPath, "<html><body><p>Sample content</p></body></html>");
            }

            var formats = new List<string> { "JPEG", "PNG", "BMP", "GIF", "TIFF" };
            var results = ConvertMhtmlToFormats(mhtmlPath, formats);

            foreach (var kvp in results)
            {
                Console.WriteLine($"{kvp.Key}: {(kvp.Value ? "Success" : "Failed")}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static Dictionary<string, bool> ConvertMhtmlToFormats(string mhtmlPath, IEnumerable<string> formats)
    {
        var result = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        foreach (var format in formats)
        {
            bool success = false;
            try
            {
                ImageFormat imgFormat = GetImageFormat(format);
                string extension = GetExtension(imgFormat);
                string tempOutputPath = Path.Combine(Path.GetTempPath(), $"output_{Guid.NewGuid()}{extension}");

                using (FileStream inputStream = File.OpenRead(mhtmlPath))
                {
                    var options = new Aspose.Html.Saving.ImageSaveOptions(imgFormat);
                    Aspose.Html.Converters.Converter.ConvertMHTML(inputStream, options, tempOutputPath);
                }

                if (File.Exists(tempOutputPath) && new FileInfo(tempOutputPath).Length > 0)
                {
                    success = true;
                    // Optionally read the bytes into memory (not required for the flag)
                    // byte[] bytes = File.ReadAllBytes(tempOutputPath);
                }

                // Clean up temporary file
                if (File.Exists(tempOutputPath))
                {
                    File.Delete(tempOutputPath);
                }
            }
            catch
            {
                success = false;
            }

            result[format] = success;
        }

        return result;
    }

    static ImageFormat GetImageFormat(string format)
    {
        switch (format.Trim().ToUpperInvariant())
        {
            case "JPEG":
                return ImageFormat.Jpeg;
            case "PNG":
                return ImageFormat.Png;
            case "BMP":
                return ImageFormat.Bmp;
            case "GIF":
                return ImageFormat.Gif;
            case "TIFF":
                return ImageFormat.Tiff;
            default:
                throw new ArgumentException($"Unsupported image format: {format}");
        }
    }

    static string GetExtension(ImageFormat format)
    {
        if (format == ImageFormat.Jpeg) return ".jpg";
        if (format == ImageFormat.Png) return ".png";
        if (format == ImageFormat.Bmp) return ".bmp";
        if (format == ImageFormat.Gif) return ".gif";
        if (format == ImageFormat.Tiff) return ".tiff";
        throw new ArgumentException("Unsupported image format for extension mapping.");
    }
}