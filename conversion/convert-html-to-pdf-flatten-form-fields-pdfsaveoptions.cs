// Convert an HTML file to PDF flattening all form fields via PdfSaveOptions.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string sourcePath = "sample.html";
            string resultPath = "output.pdf";

            // Create a minimal HTML file with a form field if it does not exist
            if (!File.Exists(sourcePath))
            {
                string htmlContent = "<!DOCTYPE html><html><body><form><input type=\"text\" name=\"field\" value=\"Sample\"></form></body></html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Configure PDF save options to flatten form fields
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            options.FormFieldBehaviour = Aspose.Html.Rendering.Pdf.FormFieldBehaviour.Flattened;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, resultPath);

            Console.WriteLine("Conversion completed successfully. PDF saved to: " + resultPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}