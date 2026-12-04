// Implement batch conversion of a folder of SVG files to JPEG with uniform quality.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputFolder = "InputSvgs";
            string outputFolder = "OutputJpegs";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            // Ensure input folder exists; create a sample SVG if none found
            if (!Directory.Exists(inputFolder))
                Directory.CreateDirectory(inputFolder);

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg", SearchOption.TopDirectoryOnly);
            if (svgFiles.Length == 0)
            {
                // Create a minimal sample SVG file
                string samplePath = Path.Combine(inputFolder, "sample.svg");
                File.WriteAllText(samplePath,
@"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
  <rect width='200' height='200' fill='red'/>
</svg>");
                svgFiles = new[] { samplePath };
            }

            int total = svgFiles.Length;
            for (int i = 0; i < total; i++)
            {
                string svgPath = svgFiles[i];
                string outputPath = Path.Combine(outputFolder,
                    Path.GetFileNameWithoutExtension(svgPath) + ".jpg");

                var options = new Aspose.Html.Saving.ImageSaveOptions(
                    Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                options.BackgroundColor = System.Drawing.Color.White;
                options.UseAntialiasing = true;

                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);

                int percent = (i + 1) * 100 / total;
                Console.WriteLine($"Converted {i + 1}/{total} ({percent}%) - {Path.GetFileName(outputPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}