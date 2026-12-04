// Load an SVG file and convert it to MHTML using MHTMLSaveOptions via Converter.ConvertHTML.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.svg";
            if (!System.IO.File.Exists(inputPath))
            {
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"100\" height=\"100\"><rect width=\"100\" height=\"100\" fill=\"red\"/></svg>";
                System.IO.File.WriteAllText(inputPath, svgContent);
            }

            string outputPath = "output.mhtml";

            var options = new Aspose.Html.Saving.MHTMLSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

            System.Console.WriteLine("SVG converted to MHTML successfully. Output: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}