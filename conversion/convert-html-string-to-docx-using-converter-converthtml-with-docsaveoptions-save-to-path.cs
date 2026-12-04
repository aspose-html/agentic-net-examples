// Convert an HTML string to DOCX using the one-line Converter.ConvertHTML overload with DocSaveOptions and save to a path.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<html><body><p>Hello World</p></body></html>";
            string baseUri = "about:blank";
            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            string outputPath = "output.docx";

            Aspose.Html.Converters.Converter.ConvertHTML(html, baseUri, options, outputPath);
            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}