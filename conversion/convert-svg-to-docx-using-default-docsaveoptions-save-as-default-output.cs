// Convert an SVG file to DOCX using default DocSaveOptions and save as default_output.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = System.AppDomain.CurrentDomain.BaseDirectory;
            string sourcePath = System.IO.Path.Combine(dataDir, "sample.svg");
            string outputPath = System.IO.Path.Combine(dataDir, "default_output.docx");

            if (!System.IO.File.Exists(sourcePath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, svgContent);
            }

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            Console.WriteLine("SVG converted to DOCX successfully: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}