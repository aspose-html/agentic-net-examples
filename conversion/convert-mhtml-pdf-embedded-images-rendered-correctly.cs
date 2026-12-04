// Convert MHTML to PDF and ensure that all embedded images are rendered correctly.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            System.IO.Stream stream = null;
            try
            {
                stream = System.IO.File.OpenRead(inputPath);
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
                Console.WriteLine("MHTML successfully converted to PDF.");
            }
            finally
            {
                if (stream != null)
                {
                    stream.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}