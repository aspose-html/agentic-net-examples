// Load sample.html, set DocSaveOptions.DocumentFormat to DOCX explicitly, then save DOCX as explicit_doc.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "explicit_doc.docx";

            // Create a minimal sample.html if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose!</h1></body></html>";
                System.IO.File.WriteAllText(sourcePath, htmlContent);
            }

            var options = new Aspose.Html.Saving.DocSaveOptions();
            options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}