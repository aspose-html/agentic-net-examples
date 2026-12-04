// Load sample.html, instantiate DocSaveOptions with default constructor, then save DOCX as default_doc.docx.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            if (!System.IO.File.Exists(sourcePath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose.HTML!</p></body></html>";
                System.IO.File.WriteAllText(sourcePath, minimalHtml);
            }

            string outputPath = "default_doc.docx";

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(sourcePath, options, outputPath);

            Console.WriteLine("Conversion completed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}