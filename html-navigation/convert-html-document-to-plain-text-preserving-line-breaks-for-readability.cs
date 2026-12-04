// Convert the HTML document to plain text while preserving line breaks for readability.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><h1>Hello</h1><p>This is a paragraph.</p></body></html>";
            string baseUri = "about:blank";

            Aspose.Html.Saving.TextSaveOptions options = new Aspose.Html.Saving.TextSaveOptions();

            string outputPath = System.IO.Path.GetTempFileName();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            string plainText = System.IO.File.ReadAllText(outputPath);
            Console.WriteLine("Plain text output:");
            Console.WriteLine(plainText);

            System.IO.File.Delete(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}