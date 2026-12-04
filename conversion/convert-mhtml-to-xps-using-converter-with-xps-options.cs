// Convert an MHTML file to XPS using Converter.ConvertMHTML with XpsSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.xps";

            if (!File.Exists(inputPath))
            {
                string mhtmlContent = "From: <test@example.com>\nSubject: Test\n\n<html><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, mhtmlContent);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("MHTML successfully converted to XPS.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Conversion failed: " + ex.Message);
        }
    }
}