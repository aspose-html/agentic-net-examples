// After each conversion, verify that the output PDF or HTML file exists and is not empty before proceeding.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(
                    inputPath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello Aspose HTML</h1></body></html>"
                );
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            if (!System.IO.File.Exists(outputPath))
            {
                throw new System.Exception("PDF file was not created.");
            }

            if (new System.IO.FileInfo(outputPath).Length == 0)
            {
                throw new System.Exception("PDF file is empty.");
            }

            Console.WriteLine("Conversion succeeded. PDF file created at: " + System.IO.Path.GetFullPath(outputPath));
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}