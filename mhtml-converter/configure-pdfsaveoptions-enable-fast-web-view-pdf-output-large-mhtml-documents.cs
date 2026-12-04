// Configure PdfSaveOptions to enable fast web view for PDF output generated from large MHTML documents.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            if (!File.Exists(inputPath))
            {
                // Create a minimal MHTML file (simple HTML content)
                string minimalMhtml = "<html><body><h1>Hello, MHTML!</h1></body></html>";
                File.WriteAllText(inputPath, minimalMhtml);
            }

            using (FileStream stream = File.OpenRead(inputPath))
            {
                PdfSaveOptions options = new PdfSaveOptions();
                // Note: Fast web view is not exposed as a property on PdfSaveOptions in this API version.
                // If supported, it would be enabled here.

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}