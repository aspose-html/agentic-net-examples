// Load email.html using HTMLDocument, convert to MHTML with default options, and save email.mhtml.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "email.html";
            string outputPath = "email.mhtml";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<html><body><p>Hello, World!</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);
            var options = new Aspose.Html.Saving.MHTMLSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}