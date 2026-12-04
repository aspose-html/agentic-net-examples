// Load an SVG file and perform a one-line conversion to XPS using default XpsSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.svg";
            string outputPath = "output.xps";

            if (!System.IO.File.Exists(sourcePath))
            {
                string sampleSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(sourcePath, sampleSvg);
            }

            Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            System.Console.WriteLine("SVG to XPS conversion completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}