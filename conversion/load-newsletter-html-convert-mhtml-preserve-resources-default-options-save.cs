// Load newsletter.html using HTMLDocument, convert to MHTML preserving resources with default options, and save newsletter_full.mhtml.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "newsletter.html";
            string outputPath = "newsletter_full.mhtml";

            var document = new Aspose.Html.HTMLDocument(sourcePath);
            var options = new Aspose.Html.Saving.MHTMLSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            System.Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}