// Create a console application that reads SVG file paths from a text file and converts each to PDF.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input list file and output folder
            string inputFile = "svg_paths.txt";
            string outputFolder = "output_pdfs";

            // Ensure a sample SVG exists and create input list if missing
            string sampleSvgPath = "sample.svg";
            if (!System.IO.File.Exists(sampleSvgPath))
            {
                string sampleSvgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(sampleSvgPath, sampleSvgContent);
            }
            if (!System.IO.File.Exists(inputFile))
            {
                System.IO.File.WriteAllText(inputFile, sampleSvgPath);
            }

            // Ensure output directory exists
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            // Read SVG paths from the text file
            string[] svgPaths = System.IO.File.ReadAllLines(inputFile);

            foreach (string rawPath in svgPaths)
            {
                string svgPath = rawPath.Trim();
                if (string.IsNullOrEmpty(svgPath))
                    continue;

                // Determine PDF output path
                string fileNameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(svgPath);
                string pdfPath = System.IO.Path.Combine(outputFolder, fileNameWithoutExt + ".pdf");

                // Convert SVG to PDF
                var options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);
                Console.WriteLine($"Converted '{svgPath}' to '{pdfPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}