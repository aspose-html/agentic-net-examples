// Configure DocSaveOptions to embed fonts in the DOCX output for consistent rendering across platforms.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "output.docx";

            if (!System.IO.File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"><title>Sample</title></head><body><p>Hello, World!</p></body></html>";
                System.IO.File.WriteAllText(sourcePath, htmlContent);
            }

            Aspose.Html.Saving.DocSaveOptions options = new Aspose.Html.Saving.DocSaveOptions();
            options.FontEmbeddingRule = Aspose.Html.Rendering.Doc.FontEmbeddingRule.Full;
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