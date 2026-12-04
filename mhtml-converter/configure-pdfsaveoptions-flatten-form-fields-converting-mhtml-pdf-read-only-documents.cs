// Configure PdfSaveOptions to flatten form fields when converting MHTML to PDF for read‑only documents.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.mhtml";
            string resultPath = "output.pdf";

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;

            Aspose.Html.Converters.Converter.ConvertMHTML(sourcePath, options, resultPath);

            Console.WriteLine("MHTML has been successfully converted to PDF with flattened form fields.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}