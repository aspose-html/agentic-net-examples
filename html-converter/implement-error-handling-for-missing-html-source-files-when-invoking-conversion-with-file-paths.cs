// Implement error handling for missing HTML source files when invoking Converter.ConvertHTML with file paths.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "output.xps";

            // Create save options for XPS format
            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

            // Verify that the source HTML file exists
            if (!System.IO.File.Exists(sourcePath))
            {
                throw new System.IO.FileNotFoundException($"Source file not found: {sourcePath}");
            }

            // Perform the conversion
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (System.IO.FileNotFoundException ex)
        {
            Console.WriteLine($"File error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}