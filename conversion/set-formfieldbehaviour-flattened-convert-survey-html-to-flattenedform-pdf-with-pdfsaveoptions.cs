// Set FormFieldBehaviour to Flattened, convert survey.html to FlattenedForm.pdf with PdfSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "survey.html";
            string resultPath = "FlattenedForm.pdf";
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;
            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, resultPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}