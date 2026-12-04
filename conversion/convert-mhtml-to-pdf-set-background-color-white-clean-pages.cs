// Convert MHTML to PDF and set PdfSaveOptions.BackgroundColor to white for clean pages.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string mhtmlPath = "sample.mhtml";
            string pdfPath = "output.pdf";

            using (System.IO.FileStream stream = System.IO.File.OpenRead(mhtmlPath))
            {
                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.BackgroundColor = System.Drawing.Color.White;

                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, pdfPath);
                System.Console.WriteLine("MHTML has been successfully converted to PDF.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}