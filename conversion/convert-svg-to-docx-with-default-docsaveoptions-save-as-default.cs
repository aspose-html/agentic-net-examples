// Convert an SVG file to DOCX with default DocSaveOptions and save as default.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input SVG file
            string dataDir = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Data");
            System.IO.Directory.CreateDirectory(dataDir);
            string sourcePath = System.IO.Path.Combine(dataDir, "sample.svg");
            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            // Prepare output DOCX path
            string outputDir = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Output");
            System.IO.Directory.CreateDirectory(outputDir);
            string outputPath = System.IO.Path.Combine(outputDir, "default.docx");

            // Convert SVG to DOCX using default options
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}