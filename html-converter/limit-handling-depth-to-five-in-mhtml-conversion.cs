// Limit handling depth to five in MHTML conversion by setting MaxHandlingDepth in MHTMLSaveOptions.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello, MHTML!</h1></body></html>";
            string outputPath = "output.mhtml";

            var options = new Aspose.Html.Saving.MHTMLSaveOptions();
            options.ResourceHandlingOptions.MaxHandlingDepth = 5;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, options, outputPath);

            Console.WriteLine("MHTML file saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}