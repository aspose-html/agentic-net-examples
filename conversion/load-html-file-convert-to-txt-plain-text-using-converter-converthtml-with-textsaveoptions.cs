// Load an HTML file and convert it to TXT plain text using Converter.ConvertHTML with TextSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.txt";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><h1>Hello World</h1><p>This is a test.</p></body></html>");
            }

            Aspose.Html.Saving.TextSaveOptions options = new Aspose.Html.Saving.TextSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}