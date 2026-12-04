// Render an MHTML file to PDF while preserving form fields and interactive elements.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Path to the source MHTML file
            string sourcePath = "sample.mhtml";
            // Path for the resulting PDF file
            string resultPath = "output.pdf";

            // Create PDF save options (default preserves form fields)
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert MHTML to PDF
            Aspose.Html.Converters.Converter.ConvertMHTML(sourcePath, options, resultPath);

            System.Console.WriteLine("MHTML has been successfully converted to PDF.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}