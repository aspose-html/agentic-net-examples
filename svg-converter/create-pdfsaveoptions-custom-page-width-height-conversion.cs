// Create PdfSaveOptions with custom page width and height for PDF conversion.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "output.pdf";

            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "<html><body><h1>Hello PDF</h1></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);

            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5f),
                Aspose.Html.Drawing.Length.FromInches(11f));

            var margin = new Aspose.Html.Drawing.Margin(0);
            var page = new Aspose.Html.Drawing.Page(pageSize, margin);

            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.PageSetup.AnyPage = page;

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}