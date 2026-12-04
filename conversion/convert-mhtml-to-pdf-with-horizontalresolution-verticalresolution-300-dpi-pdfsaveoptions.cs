// Convert MHTML to PDF with HorizontalResolution and VerticalResolution set to 300 DPI using PdfSaveOptions.

using System;
using System.IO;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "sample.mhtml";
                string outputPath = "output.pdf";

                using (Stream stream = File.OpenRead(inputPath))
                {
                    PdfSaveOptions options = new PdfSaveOptions();
                    options.HorizontalResolution = 300;
                    options.VerticalResolution = 300;

                    Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                }

                Console.WriteLine("MHTML to PDF conversion completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}