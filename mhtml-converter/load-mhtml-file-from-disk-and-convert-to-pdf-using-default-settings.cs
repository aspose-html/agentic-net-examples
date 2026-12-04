// Load an MHTML file from disk and convert it to PDF using default settings.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            // Create a minimal MHTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string minimalMhtml = @"From: <saved by Aspose>
Subject: Sample MHTML

<html><body><h1>Hello, MHTML!</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, minimalMhtml);
            }

            // Open the MHTML file as a stream
            using (System.IO.Stream stream = System.IO.File.OpenRead(inputPath))
            {
                // Create PDF save options with default settings
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

                // Convert MHTML to PDF
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, pdfOptions, outputPath);
            }

            System.Console.WriteLine("Conversion completed successfully.");
            System.Console.WriteLine($"Input:  {inputPath}");
            System.Console.WriteLine($"Output: {outputPath}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("An error occurred during conversion:");
            System.Console.WriteLine(ex.Message);
        }
    }
}