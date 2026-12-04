// Write a console application that reads SVG file paths from a text file and converts them to XPS.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string listPath = "svglist.txt";

            // Create a sample SVG and list file if they don't exist
            if (!File.Exists(listPath))
            {
                string sampleSvgPath = "sample.svg";
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"red\"/></svg>";
                File.WriteAllText(sampleSvgPath, svgContent);
                File.WriteAllLines(listPath, new[] { sampleSvgPath });
                Console.WriteLine($"Created sample SVG and list file: {sampleSvgPath}");
            }

            string[] svgPaths = File.ReadAllLines(listPath);
            foreach (string line in svgPaths)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string sourcePath = line.Trim();
                if (!File.Exists(sourcePath))
                {
                    Console.WriteLine($"SVG file not found: {sourcePath}");
                    continue;
                }

                string outputPath = Path.ChangeExtension(sourcePath, ".xps");

                // Configure XPS save options
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.HorizontalResolution = 300;
                options.VerticalResolution = 300;
                options.BackgroundColor = System.Drawing.Color.AliceBlue;

                Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(800, 600),
                    new Aspose.Html.Drawing.Margin(10, 10, 10, 10));
                options.PageSetup.AnyPage = page;

                // Convert SVG to XPS
                Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);
                Console.WriteLine($"Converted '{sourcePath}' to XPS: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}