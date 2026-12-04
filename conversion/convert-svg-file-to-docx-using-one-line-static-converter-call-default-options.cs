// Convert an SVG file to DOCX using one-line static Converter call with default options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Ensure input and output directories exist
            string dataDir = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Data");
            string outputDir = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Output");
            System.IO.Directory.CreateDirectory(dataDir);
            System.IO.Directory.CreateDirectory(outputDir);

            // Create a minimal SVG file if it does not exist
            string sourcePath = System.IO.Path.Combine(dataDir, "sample.svg");
            if (!System.IO.File.Exists(sourcePath))
            {
                string minimalSvg = @"<svg xmlns=""http://www.w3.org/2000/svg"" width=""100"" height=""100""><rect width=""100"" height=""100"" fill=""red""/></svg>";
                System.IO.File.WriteAllText(sourcePath, minimalSvg);
            }

            string outputPath = System.IO.Path.Combine(outputDir, "result.docx");

            // Default conversion options
            var options = new Aspose.Html.Saving.DocSaveOptions();

            // One-line conversion call
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG successfully converted to DOCX at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}