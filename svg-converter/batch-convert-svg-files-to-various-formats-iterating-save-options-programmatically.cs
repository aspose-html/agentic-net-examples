// Batch convert a list of SVG files to various formats by iterating over save options programmatically.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = @"C:\SvgInput";
            string outputFolder = @"C:\SvgOutput";

            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            string[] svgFiles = System.IO.Directory.GetFiles(inputFolder, "*.svg");
            int total = svgFiles.Length;

            for (int i = 0; i < total; i++)
            {
                string svgPath = svgFiles[i];
                string baseFileName = System.IO.Path.GetFileNameWithoutExtension(svgPath);

                using (Aspose.Html.Dom.Svg.SVGDocument document = new Aspose.Html.Dom.Svg.SVGDocument(svgPath))
                {
                    // Define target formats
                    string[] extensions = { ".png", ".jpg", ".bmp", ".tiff" };
                    Aspose.Html.Rendering.Image.ImageFormat[] formats = {
                        Aspose.Html.Rendering.Image.ImageFormat.Png,
                        Aspose.Html.Rendering.Image.ImageFormat.Jpeg,
                        Aspose.Html.Rendering.Image.ImageFormat.Bmp,
                        Aspose.Html.Rendering.Image.ImageFormat.Tiff
                    };

                    for (int f = 0; f < extensions.Length; f++)
                    {
                        string outputPath = System.IO.Path.Combine(outputFolder, baseFileName + extensions[f]);

                        Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
                        options.HorizontalResolution = 300;
                        options.VerticalResolution = 300;
                        options.BackgroundColor = System.Drawing.Color.White;
                        options.UseAntialiasing = true;
                        options.Format = formats[f];

                        Aspose.Html.Converters.Converter.ConvertSVG(document, options, outputPath);
                    }
                }

                int percent = (i + 1) * 100 / total;
                Console.WriteLine($"Converted {i + 1}/{total} ({percent}%) - {baseFileName}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}