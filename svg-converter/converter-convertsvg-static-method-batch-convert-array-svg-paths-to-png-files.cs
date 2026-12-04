// Use Converter.ConvertSVG static method to batch convert an array of SVG paths into PNG files.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input SVG file paths
            string[] svgFiles = new string[]
            {
                "sample1.svg",
                "sample2.svg"
            };

            // Ensure sample SVG files exist
            string sampleSvgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
            for (int i = 0; i < svgFiles.Length; i++)
            {
                string path = svgFiles[i];
                if (!System.IO.File.Exists(path))
                {
                    System.IO.File.WriteAllText(path, sampleSvgContent);
                }
            }

            // Output folder
            string outputFolder = "output";
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            // Image save options
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;
            options.BackgroundColor = System.Drawing.Color.White;
            options.UseAntialiasing = true;

            // Batch conversion
            for (int i = 0; i < svgFiles.Length; i++)
            {
                string svgPath = svgFiles[i];
                string outputPath = System.IO.Path.Combine(outputFolder,
                    System.IO.Path.GetFileNameWithoutExtension(svgPath) + ".png");

                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, outputPath);
                Console.WriteLine($"Converted {System.IO.Path.GetFileName(svgPath)} to {System.IO.Path.GetFileName(outputPath)}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}