// Create a reusable extension method that wraps Converter.ConvertMHTML with default options for quick usage.

using System;
using System.IO;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "output.mhtml";

                // Create a minimal HTML file if it does not exist
                if (!File.Exists(inputPath))
                {
                    File.WriteAllText(inputPath, "<html><body><h1>Hello World</h1></body></html>");
                }

                var options = new Aspose.Html.Saving.MHTMLSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(inputPath, options, outputPath);

                Console.WriteLine($"MHTML file saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}