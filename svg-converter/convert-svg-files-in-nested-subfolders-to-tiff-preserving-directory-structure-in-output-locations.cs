// Convert SVG files located in nested subfolders to TIFF, preserving directory structure in output locations.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = @"C:\InputSvg";
            string outputFolder = @"C:\OutputTiff";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg", SearchOption.AllDirectories);
            int total = svgFiles.Length;

            for (int i = 0; i < total; i++)
            {
                string svgPath = svgFiles[i];
                string relativePath = Path.GetRelativePath(inputFolder, svgPath);
                string tiffRelative = Path.ChangeExtension(relativePath, ".tiff");
                string tiffPath = Path.Combine(outputFolder, tiffRelative);
                string tiffDir = Path.GetDirectoryName(tiffPath);
                if (!Directory.Exists(tiffDir))
                    Directory.CreateDirectory(tiffDir);

                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath))
                {
                    Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Tiff);
                    options.Compression = Aspose.Html.Rendering.Image.Compression.None;
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;

                    Aspose.Html.Converters.Converter.ConvertSVG(document, options, tiffPath);
                }

                int percent = (i + 1) * 100 / total;
                Console.WriteLine($"Converted {i + 1}/{total} ({percent}%) - {Path.GetFileName(tiffPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}