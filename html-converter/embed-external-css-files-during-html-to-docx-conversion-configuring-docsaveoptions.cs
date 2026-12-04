// Embed external CSS files during HTML to DOCX conversion by configuring DocSaveOptions accordingly.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML and external CSS files
            string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "Data");
            Directory.CreateDirectory(dataDir);

            string cssPath = Path.Combine(dataDir, "style.css");
            File.WriteAllText(cssPath, "h1 { color: red; }");

            string htmlContent = "<!DOCTYPE html><html><head><link rel=\"stylesheet\" href=\"style.css\"></head><body><h1>Hello, World!</h1></body></html>";

            // Load HTML document with base URI pointing to the folder containing the CSS file
            string baseUri = new Uri(dataDir + Path.DirectorySeparatorChar).AbsoluteUri;
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            // Configure DocSaveOptions
            var saveOptions = new Aspose.Html.Saving.DocSaveOptions();
            // Set output format explicitly (DOCX is default for DocSaveOptions)
            saveOptions.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            string outputPath = Path.Combine(dataDir, "output.docx");

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, saveOptions, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to:");
            Console.WriteLine(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during conversion:");
            Console.WriteLine(ex.Message);
        }
    }
}