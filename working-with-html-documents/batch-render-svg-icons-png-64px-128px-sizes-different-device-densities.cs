// Batch render SVG icons to PNG at 64 px and 128 px sizes for different device densities.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputSvgs";
            string outputFolder = "OutputPngs";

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
                    // 64 px output
                    Aspose.Html.Saving.ImageSaveOptions options64 = new Aspose.Html.Saving.ImageSaveOptions();
                    options64.HorizontalResolution = 64;
                    options64.VerticalResolution = 64;
                    options64.BackgroundColor = System.Drawing.Color.White;
                    options64.UseAntialiasing = true;
                    string outputPath64 = System.IO.Path.Combine(outputFolder, baseFileName + "_64.png");
                    Aspose.Html.Converters.Converter.ConvertSVG(document, options64, outputPath64);

                    // 128 px output
                    Aspose.Html.Saving.ImageSaveOptions options128 = new Aspose.Html.Saving.ImageSaveOptions();
                    options128.HorizontalResolution = 128;
                    options128.VerticalResolution = 128;
                    options128.BackgroundColor = System.Drawing.Color.White;
                    options128.UseAntialiasing = true;
                    string outputPath128 = System.IO.Path.Combine(outputFolder, baseFileName + "_128.png");
                    Aspose.Html.Converters.Converter.ConvertSVG(document, options128, outputPath128);
                }

                int percent = (i + 1) * 100 / total;
                System.Console.WriteLine($"Converted {i + 1}/{total} ({percent}%) - {baseFileName}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}