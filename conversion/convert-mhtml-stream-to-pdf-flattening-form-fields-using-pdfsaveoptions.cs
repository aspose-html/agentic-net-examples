// Convert an MHTML stream to PDF flattening form fields using PdfSaveOptions.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.mhtml";
            string outputPath = "output.pdf";

            if (!System.IO.File.Exists(inputPath))
            {
                string mhtmlContent = "From: <test@example.com>\nSubject: Test\n\n<html><body><form><input type='text' name='field' value='Hello'></form></body></html>";
                System.IO.File.WriteAllText(inputPath, mhtmlContent);
            }

            using (System.IO.FileStream stream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;
                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
            }

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}